using GameLibrary.App.Models;

namespace GameLibrary.App.Data;

/// <summary>Generic in-memory store of records identified by ID.</summary>
public interface IRepository<T> where T : IEntity
{
    int Count { get; }
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Add(T item);
    bool Remove(int id);
}
