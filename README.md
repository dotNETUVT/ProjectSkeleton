# Dungeon Key Run

Dungeon Key Run is a small top-down grid game built on the ProjectSkeleton SDL starter. Move through the dungeon, collect coins and the key, avoid guards and traps, then reach the exit.

## How to play

- Move with `WASD` or arrow keys.
- Collect coins for points.
- Pick up the key before entering the exit.
- Avoid red guards and traps.
- Press `R` to restart after winning or losing.
- Press `Esc` to quit.

## Build and run

```bash
dotnet run
```

The game saves the best score to `highscore.json` between runs.

## Assignment checklist

- Game loop: input, update, render are split between `InputLogic`, `GameLogic`, and `GameRenderer`.
- User input: keyboard movement, restart, quit.
- Win/lose condition: escape with the key, or lose to guards/traps.
- State: tile map, player, key, coins, enemies, score, move count.
- Persistence: high score is saved and loaded from disk.
- C# features: interfaces, inheritance, records, LINQ, async/await, pattern matching, custom exception, IDisposable.
