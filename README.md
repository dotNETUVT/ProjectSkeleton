# Snake

This is my final assignment for the .NET course. It's a Snake game built on top of the ProjectSkeleton starter. You move a snake around with the arrow keys, eat apples to grow, and try not to crash into a wall or yourself. The game saves your high score to a file so it sticks around between runs.

## Controls

- Arrow keys or WASD to move
- R to restart after you die
- ESC to quit

## How to run

You need the .NET 10 SDK. Then from the repo root:

    dotnet run

First time you run it, it'll download a NuGet package (SixLabors.ImageSharp, used to load the apple image). After that the window opens and the game starts.

## Screenshot

![Snake gameplay](screenshot.png)

## AI usage

I used Claude a lot for this project. Full details are in [AI_USAGE.md](./AI_USAGE.md).