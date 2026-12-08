using System.Collections.Concurrent;

namespace DropShot.Plugin;

internal static class PlayerRankingService
{
    private static readonly ConcurrentDictionary<string, (int Rank, string Category)> Rankings =
        new(StringComparer.OrdinalIgnoreCase);

    public static void Reset() => Rankings.Clear();

    public static void Register(string characterId, int ranking, string? gender)
    {
        if (string.IsNullOrWhiteSpace(characterId) || ranking <= 0)
            return;
        var category = string.Equals(gender, "f", StringComparison.OrdinalIgnoreCase) ? "WS" : "MS";
        Rankings[characterId] = (ranking, category);
    }

    public static bool TryGet(string characterId, out int ranking, out string category)
    {
        if (Rankings.TryGetValue(characterId, out var value))
        {
            ranking = value.Rank;
            category = value.Category;
            return true;
        }

        ranking = 0;
        category = "";
        return false;
    }

    public static string? Format(string characterId)
    {
        if (!TryGet(characterId, out var ranking, out var category))
            return null;
        return $"BWF {category} #{ranking}";
    }
}
