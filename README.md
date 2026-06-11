# Neon Survivor

Neon Survivor is a fast-paced, geometric top-down survival game built in C# utilizing the .NET 10 LTS runtime and Silk.NET for SDL2 bindings. Survive intense waves of geometric enemies for a full 3 minutes, collect XP shards to level up, and choose tactical upgrades to achieve victory.

## Features
* **Custom Game Engine**: Built from scratch over the provided skeleton, featuring a robust `Input -> Update -> Render` game loop.
* **High Performance**: Implements a strict `ObjectPool<T>` pattern for bullets, particles, and XP shards to ensure zero memory allocations during gameplay.
* **Vector Graphics**: Features a custom-built vector font system (`VectorFont.cs`) and neon-style geometric rendering without relying on external image assets.
* **Progression System**: Earn XP, level up, and select from randomized upgrades (Fire Rate, Damage, Speed, Max Health).
* **Persistent Data**: Asynchronously saves and loads lifetime stats and high scores to disk via JSON serialization.

## Build and Run Instructions
The game requires the .NET 10 SDK. It can be built and run from a clean clone using the .NET CLI.

1. Clone the repository and navigate to the project directory.
2. Ensure you have the .NET 10 SDK installed.
3. Run the following command in your terminal:
```bash
dotnet run
```

## Controls
* **W, A, S, D** or **Arrow Keys**: Move the player ship.
* **Mouse Cursor**: Aim.
* **Left Mouse Click**: Shoot.
* **1, 2, 3**: Select upgrade during the Level Up screen.
* **Spacebar**: Start game / Return to main menu.
* **ESC**: Exit the game.

## AI Usage Summary
AI tools were used for generating specific mathematical algorithms (such as radial particle dispersion and AABB collision), geometric rendering logic, the vector font dictionary, and the object pooling boilerplate. The core game state logic, input handling, and OOP architecture were manually implemented. A full disclosure of all AI-generated content can be found in the `AI_USAGE.md` file.
