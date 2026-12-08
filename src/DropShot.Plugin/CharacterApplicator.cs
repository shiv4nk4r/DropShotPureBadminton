using DropShot.Core;
using Newtonsoft.Json;

namespace DropShot.Plugin;

internal static class CharacterApplicator
{
    // Fallback pools when an exact country match is missing in the base roster.
    private static readonly Dictionary<string, string[]> AppearanceGroups = new(StringComparer.OrdinalIgnoreCase)
    {
        ["CHN"] = new[] { "CHN", "TWN", "HKG", "SGP", "MYS" },
        ["TWN"] = new[] { "TWN", "CHN", "HKG", "SGP", "JPN", "KOR" },
        ["HKG"] = new[] { "HKG", "CHN", "TWN", "SGP" },
        ["JPN"] = new[] { "JPN", "KOR", "CHN", "TWN" },
        ["KOR"] = new[] { "KOR", "JPN", "CHN", "TWN" },
        ["THA"] = new[] { "THA", "IDN", "MYS", "SGP", "VNM" },
        ["IDN"] = new[] { "IDN", "MYS", "THA", "SGP" },
        ["MYS"] = new[] { "MYS", "IDN", "SGP", "THA" },
        ["SGP"] = new[] { "SGP", "MYS", "IDN", "CHN", "THA" },
        ["IND"] = new[] { "IND", "SRI", "PAK", "BAN" },
        ["DNK"] = new[] { "DNK", "SWE", "NOR", "FIN", "GER", "NED", "GBR" },
        ["FRA"] = new[] { "FRA", "BEL", "ESP", "ITA", "GBR", "GER" },
        ["CAN"] = new[] { "CAN", "USA", "GBR", "FRA" },
        ["GBR"] = new[] { "GBR", "IRL", "CAN", "USA", "AUS" },
        ["USA"] = new[] { "USA", "CAN", "GBR" },
        ["GER"] = new[] { "GER", "AUT", "NED", "DNK", "FRA" },
        ["ESP"] = new[] { "ESP", "POR", "FRA", "ITA" },
        ["NED"] = new[] { "NED", "BEL", "GER", "DNK" },
        ["AUS"] = new[] { "AUS", "NZL", "GBR", "CAN" }
    };

    public static CharacterInfo[] Apply(CharacterInfo[] roster, IReadOnlyList<PlayerPatch> patches, Action<string> log)
    {
        if (patches.Count == 0)
            return roster;

        var list = roster.ToList();
        var byId = list.ToDictionary(c => c.id, StringComparer.Ordinal);
        var created = 0;
        var updated = 0;

        foreach (var patch in patches)
        {
            if (string.IsNullOrWhiteSpace(patch.Id))
                continue;

            if (!byId.TryGetValue(patch.Id, out var character))
            {
                if (!patch.CreateIfMissing)
                {
                    log($"Skip unknown character '{patch.Id}' (createIfMissing=false).");
                    continue;
                }

                var template = FindAppearanceTemplate(list, patch, byId);
                if (template == null)
                {
                    log($"Cannot create '{patch.Id}' — roster is empty.");
                    continue;
                }

                character = Clone(template);
                character.id = patch.Id;
                character.fake = false;
                character.isCustomizable = false;
                character.isPlayable = patch.IsPlayable ?? true;
                list.Add(character);
                byId[character.id] = character;
                created++;
                log($"Cloned '{patch.Id}' look from {template.firstName} {template.lastName} ({template.id}, {template.country}/{template.gender}).");
            }

            var countryBefore = character.country;
            ApplyFields(character, patch);
            if (!string.IsNullOrWhiteSpace(patch.Country) &&
                !string.Equals(countryBefore, patch.Country, StringComparison.OrdinalIgnoreCase))
            {
                TryApplyCountryOutfit(character);
            }

            updated++;
        }

        log($"Characters applied: {updated} patched, {created} created.");
        return list.ToArray();
    }

    private static CharacterInfo? FindAppearanceTemplate(
        List<CharacterInfo> roster,
        PlayerPatch patch,
        Dictionary<string, CharacterInfo> byId)
    {
        if (!string.IsNullOrWhiteSpace(patch.CloneFromId) &&
            byId.TryGetValue(patch.CloneFromId!, out var explicitTemplate))
            return explicitTemplate;

        var gender = patch.Gender ?? "m";
        var country = patch.Country;
        var candidates = roster.Where(c => !IsDropShotId(c.id)).ToList();
        if (candidates.Count == 0)
            candidates = roster;

        // 1) Exact country + gender
        var match = PickBest(candidates, gender, country, patch.Height, exactCountry: true);
        if (match != null)
            return match;

        // 2) Appearance group / neighboring countries + gender
        if (!string.IsNullOrWhiteSpace(country))
        {
            var group = GetAppearanceGroup(country!);
            match = PickBest(
                candidates.Where(c => group.Contains(c.country, StringComparer.OrdinalIgnoreCase)),
                gender,
                country,
                patch.Height,
                exactCountry: false);
            if (match != null)
                return match;

            // 3) Same continent via game Countries table
            var continent = TryGetContinent(country!);
            if (continent != null)
            {
                match = PickBest(
                    candidates.Where(c => string.Equals(TryGetContinent(c.country), continent, StringComparison.OrdinalIgnoreCase)),
                    gender,
                    country,
                    patch.Height,
                    exactCountry: false);
                if (match != null)
                    return match;
            }
        }

        // 4) Same gender fallback
        return PickBest(candidates, gender, country: null, patch.Height, exactCountry: false)
               ?? candidates.FirstOrDefault(c => c.isPlayable)
               ?? candidates.FirstOrDefault();
    }

    private static CharacterInfo? PickBest(
        IEnumerable<CharacterInfo> source,
        string gender,
        string? country,
        int? targetHeight,
        bool exactCountry)
    {
        var filtered = source.Where(c => string.Equals(c.gender, gender, StringComparison.OrdinalIgnoreCase));
        if (exactCountry && !string.IsNullOrWhiteSpace(country))
            filtered = filtered.Where(c => string.Equals(c.country, country, StringComparison.OrdinalIgnoreCase));

        var list = filtered.ToList();
        if (list.Count == 0)
            return null;

        // Prefer stock playable faces, then closest height.
        return list
            .OrderByDescending(c => c.isPlayable)
            .ThenBy(c => targetHeight.HasValue ? Math.Abs(c.height - targetHeight.Value) : 0)
            .ThenBy(c => c.id)
            .First();
    }

    private static string[] GetAppearanceGroup(string country)
    {
        if (AppearanceGroups.TryGetValue(country, out var group))
            return group;
        return new[] { country };
    }

    private static string? TryGetContinent(string? countryCode)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            return null;
        try
        {
            var country = Countries.fxw(countryCode);
            return country?.continent;
        }
        catch
        {
            return null;
        }
    }

    private static void TryApplyCountryOutfit(CharacterInfo character)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(character.country))
                return;
            var country = Countries.fxw(character.country);
            if (country?.Outfit != null)
                character.ftm(country.Outfit, b: true);
        }
        catch
        {
            // Outfit apply is best-effort; keep cloned look if country data is missing.
        }
    }

    private static bool IsDropShotId(string id) =>
        id.StartsWith("bwf_", StringComparison.OrdinalIgnoreCase) ||
        id.StartsWith("ds_", StringComparison.OrdinalIgnoreCase);

    private static CharacterInfo Clone(CharacterInfo source)
    {
        var json = JsonConvert.SerializeObject(source);
        var clone = JsonConvert.DeserializeObject<CharacterInfo>(json)
            ?? throw new InvalidOperationException("Failed to clone CharacterInfo.");
        return clone;
    }

    private static void ApplyFields(CharacterInfo character, PlayerPatch patch)
    {
        if (patch.FirstName != null) character.firstName = patch.FirstName;
        if (patch.LastName != null) character.lastName = patch.LastName;
        if (patch.LastNameFirst.HasValue) character.lastNameFirst = patch.LastNameFirst.Value;
        if (patch.Country != null) character.country = patch.Country;
        if (patch.Gender != null) character.gender = patch.Gender;
        if (patch.Height.HasValue) character.height = patch.Height.Value;
        if (patch.LeftHanded.HasValue) character.leftHanded = patch.LeftHanded.Value;
        if (patch.SkinTintId.HasValue) character.skinTintId = patch.SkinTintId.Value;
        if (patch.EyebrowsId.HasValue) character.eyebrowsId = patch.EyebrowsId;
        if (patch.SinglePoints.HasValue) character.singlePoints = patch.SinglePoints;
        if (patch.ServeReceiveId.HasValue) character.serveReceiveId = patch.ServeReceiveId.Value;
        if (patch.IsPlayable.HasValue) character.isPlayable = patch.IsPlayable.Value;

        // Only override hair/eyes/beard when the mod sets them. Country-matched clones
        // keep the stock face when these are omitted.
        if (!string.IsNullOrWhiteSpace(patch.Haircut) && Enum.TryParse(patch.Haircut, true, out HaircutType haircut))
            character.haircut = haircut;
        if (!string.IsNullOrWhiteSpace(patch.BeardType) && Enum.TryParse(patch.BeardType, true, out BeardType beard))
            character.beardType = beard;
        if (!string.IsNullOrWhiteSpace(patch.EyesColor) && Enum.TryParse(patch.EyesColor, true, out EyeColor eyes))
            character.eyesColor = eyes;

        if (patch.Stats != null)
        {
            character.stats ??= new CharacterStats();
            if (patch.Stats.Defense.HasValue) character.stats.defense = ClampStat(patch.Stats.Defense.Value);
            if (patch.Stats.Power.HasValue) character.stats.power = ClampStat(patch.Stats.Power.Value);
            if (patch.Stats.Precision.HasValue) character.stats.precision = ClampStat(patch.Stats.Precision.Value);
            if (patch.Stats.Speed.HasValue) character.stats.speed = ClampStat(patch.Stats.Speed.Value);
            if (patch.Stats.Stamina.HasValue) character.stats.stamina = ClampStat(patch.Stats.Stamina.Value);
        }
    }

    private static float ClampStat(float value) => Math.Max(50f, Math.Min(100f, value));
}
