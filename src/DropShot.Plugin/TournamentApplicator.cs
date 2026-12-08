using DropShot.Core;

namespace DropShot.Plugin;

internal static class TournamentApplicator
{
    public static sv[] Apply(sv[] tournaments, IReadOnlyList<TournamentPatch> patches, Action<string> log)
    {
        if (patches.Count == 0)
            return tournaments;

        var updated = 0;
        var missing = 0;
        var byId = tournaments.ToDictionary(t => t.Id, StringComparer.Ordinal);

        foreach (var patch in patches)
        {
            if (string.IsNullOrWhiteSpace(patch.Id))
                continue;

            if (!byId.TryGetValue(patch.Id, out var tournament))
            {
                missing++;
                log($"Tournament '{patch.Id}' not found — DropShot currently patches existing events only.");
                continue;
            }

            if (!string.IsNullOrWhiteSpace(patch.Series) && Enum.TryParse(patch.Series, true, out TournamentSeries series))
                tournament.Series = series;
            if (patch.Stadium != null)
                tournament.Stadium = patch.Stadium;
            if (patch.CountryCode != null)
                tournament.CountryCode = patch.CountryCode;
            if (patch.Week.HasValue)
                tournament.Week = patch.Week;
            if (patch.WinPoints != null && patch.WinPoints.Length > 0)
                tournament.WinPoints = patch.WinPoints;
            updated++;
        }

        log($"Tournaments applied: {updated} patched, {missing} missing.");
        return tournaments;
    }
}
