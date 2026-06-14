# 🌱 Harvest Rush

A small top-down farming game built on the ProjectSkeleton (.NET 10 + Silk.NET SDL2).
You walk a farmer around a 5×5 garden with **WASD**, pick a tool, and race a 60-second
clock to plant random crops, water them, let them grow, and harvest them for points before
time runs out. Your best score is saved to disk and shown on the start and game-over screens.

## Controls

| Key | Action |
| --- | --- |
| `W` `A` `S` `D` | Move the farmer |
| `1` | Select **Seeds** (plants a random crop on an empty tile) |
| `2` | Select **Watering can** (waters a planted seed so it starts growing) |
| `3` | Select **Sickle** (harvests a mature crop, or clears a wilted one) |
| `Space` / Left click | Use the selected tool on the tile you are standing on |
| `Enter` | Start the round / play again |
| `Esc` | Quit |

Crops: **Carrot** (4s, 10 pts), **Tomato** (8s, 25 pts), **Pumpkin** (15s, 50 pts).
A mature crop wilts to nothing if you leave it too long, so harvest in time.

## Build & run

Requires the **.NET 10 SDK**.

```sh
dotnet run
```

The high score is stored in `highscore.json` next to the built executable and persists
between runs.

## Gameplay loop and requirements

- **Game loop**: input → update → render in `Program.cs` (`RunLoop`).
- **User input**: `InputHandler` (discrete keys) + `Player.Move` (WASD), code written for this project.
- **Win/lose**: a 60-second round; beating your stored high score is the win, the clock
  running out ends the round.
- **State**: a `Plot[,]` garden grid, the `Player`, the list of `ITool`s, score and timer.
- **Persistence**: `SaveManager` reads/writes the high score as JSON between runs.

## Project structure

```
Program.cs            Entry point + game loop (skeleton entry kept)
Game/                 GameState, GameRenderer, InputHandler, Layout, GamePhase
Models/               Plant (+ Carrot/Tomato/Pumpkin), Plot, Player, enums
Tools/                ITool + SeedBag / WateringCan / Sickle
Interfaces/           IRenderable, ISaveable
Rendering/            IRenderer, SdlRenderer, AssetLoader, BitmapFont, Rgba
Data/                 SaveManager (JSON high score)
assets/               PNG sprites (see assets/README.txt)
```

## Assets

Pixel-art PNGs go in `assets/` (see `assets/README.txt` for the exact filenames). Any sprite
that is missing falls back to a drawn colored shape, so the game runs with or without art.

## C# features demonstrated

Interfaces (`ITool`, `IRenderable`, `ISaveable`), inheritance (`Plant` → crops), LINQ
(grid queries), pattern matching (plant state / tool rules), `IDisposable` (`AssetLoader`,
`SaveManager`), generics (`Dictionary<,>`, `Plot[,]`) and `async`/`await` (save/load).

## AI usage

See [AI_USAGE.md](AI_USAGE.md).
