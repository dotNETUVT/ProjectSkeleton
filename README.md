# The Adventure

A minimal .NET game skeleton using SDL2 (via [Silk.NET](https://github.com/dotnet/Silk.NET)). It opens a window, handles input, and draws a simple interactive line.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

Check your install:

```powershell
dotnet --version
```

You should see a `10.x` version. This project targets `net10.0`.

## Run

From the project folder:

```powershell
cd "d:\Uni\UVT\Year 3 IE\.net\ProjectSkeleton"
dotnet run
```

Or build and run the solution:

```powershell
dotnet build TheAdventure.sln
dotnet run --project TheAdventure.csproj
```

## What to expect

- An 800×800 window titled **The Adventure**
- Move the mouse to move one end of the red line
- Hold **Left Shift** while moving the mouse to move the other end
- Close the window to exit

## Visual Studio

Open `TheAdventure.sln`, set **TheAdventure** as the startup project, then press **F5** (debug) or **Ctrl+F5** (run without debugging).
