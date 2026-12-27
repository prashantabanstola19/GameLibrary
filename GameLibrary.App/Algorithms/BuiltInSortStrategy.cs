namespace GameLibrary.App.Algorithms;

/// <summary>.NET's List.Sort (introsort, not stable), for comparison with the manual sort.</summary>
public class BuiltInSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "List.Sort (built-in)";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison)
    {
        var list = items.ToList();
        list.Sort(comparison);
        return list;
    }
}
