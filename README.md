# Tetris

A playable Tetris built in C# / .NET 10 on top of the **ProjectSkeleton** starter
(SDL2 via Silk.NET).

![Gameplay](gameplaypng.png)

## Build & run

Requires the **.NET 10 SDK**. From a clean clone, in the project folder:

```bash
dotnet run
```

An 800×800 window opens and the game starts immediately.

## Controls

| Key | Action |
|-----|--------|
| ← / → | Move left / right |
| ↓ | Soft drop (small bonus points) |
| ↑ or X | Rotate (clockwise, with wall-kicks) |
| Space | Hard drop |
| P | Pause / resume |
| R | Restart (after game over) |
| Esc | Quit |

The faint grey blocks are a **ghost** showing where the piece will land. The right panel shows
score, high score, lines, level and the next piece.


### Requirements checklist

- **Game loop** — `Program.Main`.
- **Input handled in code** — `Program.HandleKeyDown`.
- **Lose condition** — a newly spawned piece colliding with the stack ends the game.
- **State beyond one variable** — the board grid, the active piece, the 7-bag queue.
- **Persistence** — high score saved to / loaded from `highscore.json`.

### Language/framework features used

LINQ, generics, interfaces, inheritance, pattern matching, custom exceptions, `IDisposable`.

## Project layout

```
Program.cs              game loop + SDL setup + input
Game/
  Grid.cs               generic 2D grid
  Tetromino.cs          the 7 pieces + rotation
  TablaJoc.cs           the playfield (collisions, line clears)
  TetrisGame.cs         rules engine
  ScoreStore.cs         high-score save/load
Rendering/
  IRenderer.cs          render interface + Rgba colour
  GameRenderer.cs       SDL renderer (IDisposable)
  PixelFont.cs          pixel font
  GameView.cs           draws one frame
KeyCodes.cs, MouseButton.cs, SdlContext.cs   (from ProjectSkeleton)
```

## AI usage

Full disclosure in 
[`AI_USAGE.md`](AI_USAGE.md).
