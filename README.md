# Dungeon Escape

Dungeon Escape is a small 2D grid-based game built on the ProjectSkeleton starter repository. Rendering and keyboard input are handled with Silk.NET.SDL.

## Goal

The player must collect the key and then reach the exit without being caught by a monster. The game contains three levels with progressively faster enemies.

- Level 1 - The Antechamber: 2 monsters
- Level 2 - The Labyrinth: 3 monsters
- Level 3 - The Catacombs: 4 monsters

The score is calculated from the elapsed time and the number of steps. The ten highest scores are saved locally between runs.

## Controls

| Key | Action |
| --- | --- |
| `WASD` or arrow keys | Move the player |
| `Enter` | Start, retry, or continue |
| `Esc` | Return to the menu; quit from the main menu |

## Build and run

Requirements: .NET 10 SDK.

```bash
dotnet restore
dotnet build
dotnet run
```

## Main C# concepts used

- interfaces and inheritance for game entities;
- a generic `Grid<T>` class for the map;
- LINQ for score sorting and filtering rendered monsters;
- pattern matching for game states, monster behaviour, and tile rendering;
- `async` and `await` for score persistence;
- custom exceptions for map loading and score persistence;
- `IDisposable` for the SDL renderer.
