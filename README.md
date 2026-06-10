# 🐍 Medieval Snake

## Description
Medieval Snake is a small 2D Snake game written in C# on .NET 10, rendered with
SDL2 via Silk.NET. You steer a helmeted snake around a fiery arena, eating burgers
to grow longer while avoiding the flame border and your own tail. The game has a
fixed-timestep loop, keyboard input, a win condition, that is to fill the
board and a lose condition, that is to hit the flames or yourself, and it saves your best
score every time.

## Gameplay
![gameplay](gif/gameplay.gif)

**Controls:** Arrow keys / WASD to move and **R** to restart after you die.

## Build & Run
Requires the [.NET 10 SDK](https://dotnet.microsoft.com/). 
From the project folder in the terminal you need to type:
dotnet run

