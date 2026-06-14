# Treasure Maze

Treasure Maze is a small console game made in C#. The player has to move around a maze, collect coins, and avoid enemies.

I chose this game because it is simple, but it still has the main things required for the project: movement, a map, enemies, coins, score, win/lose conditions, and a saved high score.

## How to run

From the project folder, run:

dotnet run

The game runs in the console.

## Controls

* W or Up Arrow: move up
* S or Down Arrow: move down
* A or Left Arrow: move left
* D or Right Arrow: move right
* R: restart
* Esc: quit

## Symbols

* P = player
* o = coin
* E = enemy
* # = blocked tile
* . = floor

## Rules

The goal is to collect all the coins without touching an enemy.

Each coin gives 10 points.

You win when there are no coins left.

You lose if an enemy reaches the same position as the player.

## High score

The game saves the best score in a file called highscore.txt.

When the game is opened again, it loads that score, so the high score stays between runs.

## C# features used

In the project I used:

* Classes for the game objects
* An interface called IGameEntity
* LINQ for checking coins and enemies
* Pattern matching with switch
* A custom exception for map errors
* async/await for loading and saving the high score

## Notes

The game is simple on purpose. I kept it as a console game because it was easier to test and it still let me focus on the C# code and the project requirements.
