namespace GameLibrary.App.Algorithms;

/// <summary>Manual merge sort: O(n log n) and stable.</summary>
public class MergeSortStrategy<T> : ISortStrategy<T>
{
    public string Name => "Merge sort (manual)";

    public List<T> Sort(IEnumerable<T> items, Comparison<T> comparison) =>
        MergeSort(items.ToList(), comparison);

    private static List<T> MergeSort(List<T> list, Comparison<T> comparison)
    {
        if (list.Count <= 1) return list;

        int middle = list.Count / 2;
        List<T> left = MergeSort(list.GetRange(0, middle), comparison);
        List<T> right = MergeSort(list.GetRange(middle, list.Count - middle), comparison);

        var merged = new List<T>(list.Count);
        int l = 0, r = 0;
        while (l < left.Count && r < right.Count)
            merged.Add(comparison(left[l], right[r]) <= 0 ? left[l++] : right[r++]);

        merged.AddRange(left.Skip(l));
        merged.AddRange(right.Skip(r));
        return merged;
    }
}
