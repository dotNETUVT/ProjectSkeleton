# Pac-man inspired maze game

This is a Pac-man inspired maze game built with C# and SDL2 (via [Silk.NET](https://github.com/dotnet/Silk.NET)). You control the player character with the arrow keys, collect all the coins in the maze, and avoid the roaming enemy. You win when every coin is collected, and you lose if an enemy catches you. Your current score and persisted high score are shown on screen, and the best score is saved to `highscore.txt` between runs. After winning or losing, press **R** to restart.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

```powershell
dotnet --version
```

You should see a `10.x` version. This project targets `net10.0`.

## Build & run

From the project folder:

```powershell
dotnet run
```

Or build first, then run:

```powershell
dotnet build TheAdventure.sln
dotnet run --project TheAdventure.csproj
```

## Controls

- **Arrow keys** — move Pac-Man
- **R** — restart after a win or loss
- **Close the window** — exit the game
