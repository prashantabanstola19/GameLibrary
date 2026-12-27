using GameLibrary.App.Models;

namespace GameLibrary.App.Data;

public interface IPlayerStore
{
    List<Player> Load();
    void Save(IEnumerable<Player> players);
}
