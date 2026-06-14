# AI Usage

For this project I used ChatGPT (GPT-5.5 Thinking) as a support tool while working on the assignment.

## How I used AI

I used ChatGPT to help me understand the project requirements, choose a simple game idea, organize the files, debug errors, and improve the documentation.

ChatGPT also helped me with some C# suggestions, especially for:

* the general game structure
* the `Game` class logic
* the `Program.cs` game loop
* the high score loading and saving in `ScoreStore`
* the map validation and custom exception
* fixing build errors and input problems

The first version was going to use the SDL window from the starter project, but the input handling was not working correctly while I tested it. After that, I changed the final version to a console grid game because it was simpler, more reliable, and easier to test.

## What I did myself

I created the GitHub fork, cloned the repository, created the `assignment/rubenbermudez10` branch, and opened the project in Visual Studio.

I manually added the files to the project, pasted and edited the code, compiled the solution many times, and tested the game while developing it.

I tested the movement, coin collection, enemy collision, restart key, quit key, and high score file. When the SDL version did not work correctly, I decided to keep the console version because it worked better and still met the assignment requirements.

I also reviewed the README text and changed some wording so it matched my project better.

## Code areas I worked on and tested

I manually created and tested the main project files, including:

* `Program.cs`
* `Game.cs`
* `Player.cs`
* `Enemy.cs`
* `Coin.cs`
* `GameMap.cs`
* `ScoreStore.cs`
* `README.md`

Some parts of these files were based on AI suggestions, but I added them manually, tested them in Visual Studio, and adjusted the project during development.

## Fully AI-generated files or regions

None.

No source file or code region was committed as a fully AI-generated block without review, testing, and adjustment.
