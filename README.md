# Dungeon Snake

Dungeon Snake is a small SDL-based Snake game built for the .NET final project. You can move through a dungeon grid, eat  3 different kinds of apples with different rarity, grow longer, and avoid the walls and your own tail. The snake changes colors upon reaching certain scores, 25 and 50. The game also has a highscore state implemented.

## Controls

- `WASD` or arrow keys: move
- `Space` or `Enter`: start/restart
- `Escape`: quit

## Build and Run

```powershell
dotnet run
```

## Gameplay

Red apples give 1 point and grow the snake by 1. Green apples give 3 points and grow the snake by 1. Gold apples give 5 points and grow the snake by 2. The game ends when the snake hits a wall or itself. Filling the board wins the game.

High score is saved between runs in the user's application data folder.

## Assets

Asset details are listed in [Assets/ASSETS.md](Assets/ASSETS.md).

## Gameplay Demo

[Gameplay-Demo.mp4](Gameplay-Demo.mp4)
