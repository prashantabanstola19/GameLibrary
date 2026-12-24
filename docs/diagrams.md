# UML diagrams

## Class diagram
```mermaid
classDiagram
    direction LR
    class IEntity { <<interface>> +Id int }
    class Player {
        <<abstract>>
        +Id int
        +Username string
        +Games List~GameStat~
        +TotalHours double
        +TopScore int
        +Category string
        +CalculateRating() double
        +RecordSession(game, hours, score)
    }
    class GameStat { +GameName string +HoursPlayed double +HighScore int }
    class IRepository~T~ { <<interface>> +GetAll() +GetById(id) +Add(item) +Remove(id) }
    class IPlayerStore { <<interface>> +Load() +Save(players) }
    class ILogger { <<interface>> +Log(message) }
    class ISortStrategy~T~ { <<interface>> +Sort(items, comparison) }
    class Report { <<abstract>> +Title string +Generate(players, sorter, top) +ExportCsv(path, players)$ #Compare(a, b)* int }
    class PlayerService { +AddPlayer() +RecordSession() +CorrectStats() +RenamePlayer() +RemovePlayer() +FindById() +FindByUsername() }
    class ConsoleMenu { +Run() }
    class PlayerFactory { +Create(type, id, username)$ Player }
    class SearchAlgorithms { +BinarySearchById()$ +LinearSearchByUsername()$ }

    IEntity <|.. Player
    Player <|-- CasualPlayer
    Player <|-- CompetitivePlayer
    Player *-- "0..*" GameStat
    IRepository~T~ <|.. PlayerRepository
    PlayerRepository o-- "0..*" Player
    IPlayerStore <|.. JsonPlayerStore
    ILogger <|.. FileLogger
    ISortStrategy~T~ <|.. MergeSortStrategy~T~
    ISortStrategy~T~ <|.. BuiltInSortStrategy~T~
    Report <|-- MostActiveReport
    Report <|-- TopScoreReport
    Report <|-- RatingReport
    ConsoleMenu --> PlayerService
    ConsoleMenu ..> Report
    ConsoleMenu --> ISortStrategy~T~
    ConsoleMenu --> ILogger
    PlayerService --> IRepository~T~
    PlayerService --> IPlayerStore
    PlayerService --> ILogger
    PlayerService ..> PlayerFactory
    PlayerService ..> SearchAlgorithms
    PlayerRepository ..> SearchAlgorithms
    JsonPlayerStore --> ILogger
```

## Sequence diagram: recording a play session
```mermaid
sequenceDiagram
    actor User
    participant M as ConsoleMenu
    participant S as PlayerService
    participant R as PlayerRepository
    participant P as Player
    participant J as JsonPlayerStore
    participant L as FileLogger
    User->>M: ID, game, hours, score
    M->>S: RecordSession(id, game, hours, score)
    S->>R: GetById(id)
    R-->>S: player or null
    alt player not found
        S-->>M: KeyNotFoundException
        M->>L: Log(rejected action)
        M-->>User: error message
    else player found
        S->>P: RecordSession(game, hours, score)
        alt invalid values
            P-->>M: ArgumentException
            M->>L: Log(rejected action)
            M-->>User: error message
        else valid
            S->>R: GetAll()
            S->>J: Save(players)
            S->>L: Log(session recorded)
            M-->>User: Session recorded
        end
    end
```
