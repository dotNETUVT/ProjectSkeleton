# Ant Farm

A 2D strategy game built with .NET 10 and SDL2. Ants spawn on the left side of a 16×10 grid and walk toward the goal on the right. Place walls to trap them before they reach it. Every trapped ant scores 10 points; every ant that reaches the goal costs a life. The game ends when all 5 lives are lost.

## How to run

Requires SDL2 (`libsdl2-2.0-0` on Debian/Ubuntu).

```bash
dotnet run
```

## Controls

| Input | Action |
|---|---|
| Left click | Place / remove a wall |
| Esc | Quit |
| R | Restart after game over |

---

## Project structure

```
ProjectSkeleton/
├── Program.cs                  # Entry point — creates Game and calls Run()
├── Game.cs                     # SDL2 window, game loop, rendering, input
├── GameManager.cs              # Game state: score, lives, waves, ant ticking
├── GridManager.cs              # Grid state: wall placement, click handling
├── Ant.cs                      # Single ant — moves via BFS each tick
├── BFS.cs                      # Breadth-first search pathfinding
├── Point.cs                    # (row, col) coordinate value type
├── CellType.cs                 # Enum: Empty, Wall, Spawn, Goal
├── IUpdatable.cs               # Interface: void Update()
├── InvalidPlacementException.cs # Thrown when a wall seals off the goal
├── SdlContext.cs               # Loads the native SDL2 library at runtime
├── KeyCodes.cs                 # SDL scancode enum
├── MouseButton.cs              # Mouse button enum
└── assets/                     # PNG sprites (ant, grass, wall, spawn, pizza)
```

## File descriptions

**`Game.cs`** — The SDL2 layer. Opens a 768×520 window, runs the frame loop (Stopwatch → `GameManager.Advance(elapsed)` → render), handles keyboard and mouse input, draws cell textures and the HUD bar, and shows a native dialog on game over. PNG assets are loaded with `StbImageSharp` and uploaded as GPU textures.

**`GameManager.cs`** — Owns all game state. `Advance(TimeSpan)` accumulates elapsed time and fires ant movement every 500 ms and spawning every 800 ms. Tracks score, lives, wave number, and high score. Wave N spawns `N + 2` ants; when all are resolved the next wave begins. `ValidateWallPlacement` ensures a path from spawn to goal always exists.

**`GridManager.cs`** — Owns the `CellType[,]` grid. `HandleClick` toggles a cell between `Empty` and `Wall`, calls the validation delegate, and reverts the wall if it fails. Fires a `StatusMessage` event when a placement is rejected.

**`Ant.cs`** — Each tick, calls `BFS.FindPath` from its position to the goal. If no path exists it sets `IsTrapped`; if it reaches the goal it sets `ReachedGoal`. The game manager checks both flags and removes the ant accordingly.

**`BFS.cs`** — Standard breadth-first search. Returns the shortest path as an ordered list of `Point` steps, or `null` if the goal is unreachable. Used by both `Ant` (movement) and `GameManager` (wall validation).

**`SdlContext.cs`** — Locates and loads the correct `libSDL2` native binary for the current OS and architecture. Provided by the project skeleton.
