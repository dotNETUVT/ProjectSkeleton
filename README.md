# WordQuest

WordQuest is a small Wordle-inspired word guessing game built in C# on top of the ProjectSkeleton starter repository. The player must guess a hidden five-letter word in six attempts. After each submitted guess, the game colors each tile to show whether the letter is correct, present in another position, or absent from the word.

The game includes a graphical SDL window, an on-screen keyboard, win/loss conditions, scoring, and saved statistics between runs.

## How to Build and Run

Requirements:

- .NET 10 SDK
- Visual Studio Code with C# Dev Kit, or another C# IDE
- A platform supported by the ProjectSkeleton/Silk.NET SDL setup

## Build the project:
dotnet build
dotnet run

## How to Play
• Type letters A-Z to enter a guess.
• Press Backspace to delete a letter.
• Press Enter to submit a full five-letter guess.
• Press Escape to quit.
The player has six attempts to guess the hidden word.

## Tile Colors
• Green: the letter is correct and in the correct position.
• Yellow: the letter exists in the word but is in the wrong position.
• Gray: the letter is not in the word.

## Win and Lose Conditions
The player wins if they guess the hidden word before using all six attempts.
The player loses if they use all six attempts without guessing the word.

## Features Implemented
This project includes:
• A game loop that handles input, updates game state, and renders the window.
• Keyboard input handled in code.
• A defined win condition and lose condition.
• Game state beyond one variable, including:
    • Game state beyond one variable, including:
    • the target word
    • the current guess
    • previous guesses
    • tile feedback
    • keyboard feedback
    • saved statistics
    • Score and high-score persistence saved to disk.

## Scoring and Persistence
The score is based on how quickly the player guesses the word.

## Statistics are saved in:
wordquest_stats.json
The saved file stores:
• Number of games played
• Number of games won
• Best score
This means the game keeps statistics between multiple runs.

## C# and .NET Features Demonstrated
This project demonstrates several C# features:
• Object-oriented programming through WindowWordleGame, JsonWordQuestStatsStore, and related types.
• Interfaces through IWordQuestStatsStore.
• Records through WordQuestStats, WindowGuessResult, and Rgba.
• LINQ through methods such as Enumerable.Repeat and All.
• Async/await through the save/load methods for game statistics.
• Pattern matching through switch expressions and range checks.
• IDisposable through the SDL cleanup logic in WindowWordleGame.
