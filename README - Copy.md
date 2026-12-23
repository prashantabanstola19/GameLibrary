# Game Library & Player Stats Manager

C# console application that tracks players and their gameplay statistics for a small game studio.

## Running it
Requires the .NET 10 SDK.

    dotnet run --project GameLibrary.App
    dotnet test

In Visual Studio: open `GameLibrary.sln`, set `GameLibrary.App` as the startup project and press F5.
Data, logs and CSV reports are written to the `data` folder.

## Design choices
| Choice | Where | Reason |
|---|---|---|
| Repository pattern | `IRepository<T>`, `PlayerRepository` | Hides how records are held from the business logic |
| Strategy pattern | `ISortStrategy<T>` | Manual and built-in sorts can be swapped at run time |
| Factory pattern | `PlayerFactory` | One place creates the player subclasses |
| Inheritance and polymorphism | `Player`, `Report` | Each subclass supplies its own rating or ranking rule |
| Interfaces and injection | `ILogger`, `IPlayerStore` | Components can be replaced in tests |

## Algorithms
- Binary search by ID, O(log n). The repository keeps the list in ID order (insertion is O(n)).
- Linear search by username, O(n), allowing partial matches.
- Merge sort, O(n log n), compared with `List.Sort`.

## Error handling
- A missing data file starts an empty library.
- A malformed data file is copied to a `.bad` backup and the error is logged.
- Saving writes a temporary file first, then replaces the original.
