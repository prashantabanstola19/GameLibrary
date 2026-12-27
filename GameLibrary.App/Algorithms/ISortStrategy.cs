namespace GameLibrary.App.Algorithms;

/// <summary>Strategy pattern: sorting algorithms are interchangeable.</summary>
public interface ISortStrategy<T>
{
    string Name { get; }

    /// <summary>Returns a new sorted list; the source is not changed.</summary>
    List<T> Sort(IEnumerable<T> items, Comparison<T> comparison);
}
