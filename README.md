# Snake Game

A classic snake game built in C# on top of the ProjectSkeleton starter, using Silk.NET and SDL2 for rendering. No game engine, just raw SDL calls and a game loop written by hand.

## How to play

- arrow keys or WASD to move the snake
- eat the red food to grow and get points
- don't hit the walls or yourself or it's game over
- space or enter to restart, escape to quit (there are also buttons on screen)

Your high score is saved automatically between runs.

## Build and run

You need .NET 10 installed. Clone the repo, then from the repo root run:

```
dotnet restore
dotnet build
dotnet run
```

Or just `dotnet run` directly, it will restore and build automatically. Tested on Windows.

## What's in the code

The game loop lives in Program.cs, handles input, updates game state and renders everything each frame via SDL2 through Silk.NET. Snake logic is in SnakeGame.cs, collision detection, food generation, score tracking all in there. High score gets saved to a local highscore.json using async file I/O.

Things demonstrated:

- game loop with fixed timestep (0.15s per tick)
- interface (IHighScoreRepository) with a file based implementation
- async/await for disk reads and writes
- generics via GameResult<T> used in the repository layer
- custom exception (GameException) for invalid state
- IDisposable on FileHighScoreRepository
- LINQ (.Contains, .Last()) in snake body checks
- pattern matching in direction input handling and movement
- a pixel font renderer drawn with SDL rectangles, no textures needed

## AI usage (short version)

Used Claude Sonnet 4.6 and GitHub Copilot. Around 38-40% of source lines are AI-generated, marked with // AI-generated comments in the code. That includes the PixelFont glyph table, the SDL render block and the async repository methods. The game logic, input handling, game loop structure and the C# feature classes were written by hand, AI was used mostly for suggestions and to get unstuck on specific things. Full details in AI_USAGE.md.
