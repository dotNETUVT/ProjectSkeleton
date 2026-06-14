# Treasure Escape

Treasure Escape is a small turn-based grid game built in C# on top of the ProjectSkeleton starter repository. The player moves around a 20x20 board, collects treasures, avoids enemies, and tries to reach the exit after collecting enough treasure.

The project was created for a C#/.NET assignment focused on tooling, game loops, input handling, state management, persistence, and code structure.

## Game description

The player starts in the top-left area of the map and must collect at least 5 treasures before reaching the exit. Enemies move toward the player every few turns. If an enemy reaches the player, the game is lost. If the player reaches the exit after collecting enough treasures, the game is won.

The game is intentionally simple and uses colored rectangles instead of external assets.

## Controls

| Key             | Action                                    |
| --------------- | ----------------------------------------- |
| W / Up Arrow    | Move up                                   |
| S / Down Arrow  | Move down                                 |
| A / Left Arrow  | Move left                                 |
| D / Right Arrow | Move right                                |
| R               | Restart after win/loss or during gameplay |
| Escape          | Quit the game                             |

## Visual legend

| Color      | Meaning  |
| ---------- | -------- |
| Blue       | Player   |
| Yellow     | Treasure |
| Red/Pink   | Enemy    |
| Green      | Exit     |
| Light gray | Wall     |
| Dark gray  | Floor    |

## Win and lose conditions

The player wins by collecting at least 5 treasures and then moving onto the exit tile.

The player loses if an enemy reaches the same tile as the player.

## Score and high score

Each treasure increases the player's score. The highest score is saved to disk in a local file named:

```text
highscore.json
```

The high score is loaded when the game starts and shown in the window title. The file is ignored by Git because it is generated locally during gameplay.

## Build and run instructions

Requirements:

* .NET 10 SDK
* Windows
* Git

From the project root, run:

```powershell
dotnet restore
dotnet build
dotnet run
```

The game should open in an SDL window.

## Project structure

```text
Game/
  GameState.cs
  GameStatus.cs

World/
  Position.cs
  Direction.cs
  Tile.cs
  Grid.cs

Entities/
  Player.cs
  Enemy.cs
  Treasure.cs

Rendering/
  SdlGameRenderer.cs

Persistence/
  SaveData.cs
  SaveGameException.cs
  HighScoreService.cs

Program.cs
AI_USAGE.md
README.md
```

## Main technical features

The project includes:

* a game loop with input, update, and render steps;
* keyboard input handled in code;
* a defined win condition and lose condition;
* board state, player state, enemy list, treasure list, and exit state;
* high-score persistence between runs;
* SDL/Silk.NET rendering;
* object-oriented structure using multiple classes;
* LINQ usage in game logic;
* generics through `Grid<T>`;
* pattern matching in input/status handling;
* async/await in the high-score service;
* a custom exception type for save/load errors.

## Screenshot

Add a gameplay screenshot here before submitting the pull request.

Example:

```md
![Treasure Escape gameplay](docs/gameplay.png)
```

## AI usage

AI tools were used during development. Full details are documented in:

```text
AI_USAGE.md
```
