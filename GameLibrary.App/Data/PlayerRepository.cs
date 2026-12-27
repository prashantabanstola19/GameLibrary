using GameLibrary.App.Algorithms;
using GameLibrary.App.Models;

namespace GameLibrary.App.Data;

/// <summary>Repository pattern. The list is kept in ID order so binary search can be used.</summary>
public class PlayerRepository : IRepository<Player>
{
    private readonly List<Player> _players = new();

    public int Count => _players.Count;

    public IReadOnlyList<Player> GetAll() => _players.AsReadOnly();

    public Player? GetById(int id)
    {
        int index = SearchAlgorithms.BinarySearchById(_players, id);
        return index >= 0 ? _players[index] : null;
    }

    public void Add(Player player)
    {
        int index = SearchAlgorithms.BinarySearchById(_players, player.Id);
        if (index >= 0)
            throw new InvalidOperationException($"A player with ID {player.Id} already exists.");

        _players.Insert(~index, player); // ~index is the correct insertion point
    }

    public bool Remove(int id)
    {
        int index = SearchAlgorithms.BinarySearchById(_players, id);
        if (index < 0) return false;

        _players.RemoveAt(index);
        return true;
    }
}
