# Snake Game

A classic Snake game built with C# and SDL2 (via Silk.NET) on .NET 10.

## How to Play

- **Arrow keys** or **WASD** to change direction
- Eat the red food to grow and earn points
- Avoid hitting the walls or your own tail
- **R** to restart after game over
- Score and high score are shown in the window title

## Build & Run

```bash
dotnet run
```

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Tested on Windows.

## Project Structure

```
├── Program.cs          — Entry point
├── Game.cs             — Game loop, SDL rendering, IDisposable
├── Models/
│   ├── Direction.cs    — Movement direction enum
│   ├── GridPoint.cs    — Record struct with pattern matching
│   ├── IGameObject.cs  — Interface for grid-based objects
│   ├── Snake.cs        — Snake logic (LINQ, pattern matching)
│   └── Food.cs         — Food spawning with LINQ
├── ScoreManager.cs     — High score persistence (JSON)
├── AI_USAGE.md         — AI usage disclosure
└── README.md           — This file
```

## C# Features Demonstrated

- **Interfaces** — `IGameObject` implemented by `Snake` and `Food`
- **Records** — `GridPoint` as a `readonly record struct`
- **Pattern matching** — switch expressions for direction mapping and tuple patterns
- **LINQ** — `Any()`, `SelectMany()`, `Where()`, `ToList()` for collision and spawning
- **IDisposable** — `Game` class properly cleans up SDL resources
- **Generics** — `LinkedList<GridPoint>`, `IReadOnlyList<GridPoint>`

## Game Requirements Met

1. **Game loop** — input → update → render in `Game.Run()`
2. **User input** — arrow keys / WASD handled via SDL events
3. **Lose condition** — wall collision or self collision
4. **Complex state** — snake body segments, food position, score, direction queue
5. **Persistence** — high score saved to `highscore.json` between runs