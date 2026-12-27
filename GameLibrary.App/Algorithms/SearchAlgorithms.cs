using GameLibrary.App.Models;

namespace GameLibrary.App.Algorithms;

public static class SearchAlgorithms
{
    /// <summary>
    /// O(log n) search of a list sorted by ID. Returns the index if found,
    /// otherwise the bitwise complement of the insertion point.
    /// </summary>
    public static int BinarySearchById<T>(IReadOnlyList<T> sorted, int id) where T : IEntity
    {
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            if (sorted[middle].Id == id) return middle;
            if (sorted[middle].Id < id) low = middle + 1;
            else high = middle - 1;
        }
        return ~low;
    }

    /// <summary>O(n) search for usernames containing the text, ignoring case.</summary>
    public static List<Player> LinearSearchByUsername(IEnumerable<Player> players, string text)
    {
        var matches = new List<Player>();
        foreach (Player player in players)
        {
            if (player.Username.Contains(text, StringComparison.OrdinalIgnoreCase))
                matches.Add(player);
        }
        return matches;
    }
}
