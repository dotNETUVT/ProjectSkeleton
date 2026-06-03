# Tennis Rally Challenge

A simple tennis-style game built on top of the ProjectSkeleton starter repo.

## Gameplay Overview

Tennis Rally Challenge is a one-player game where you control a paddle on the left side of the screen and try to beat a computer opponent on the right.

- Move the paddle with `W` / `S` or `Up` / `Down`.
- Matches play to `7` points.
- The opponent is controlled by a simple AI with adjustable difficulty.
- Score, rally count, and match outcome are tracked and saved between sessions.

## Main Menu

When the game starts, the menu offers the following options:

- **Start Match**: Begin a new tennis match immediately at the currently selected difficulty.
- **Difficulty**: Open the difficulty selection screen. Choose from `Easy`, `Medium`, `Hard`, or `Expert`.
- **View Stats**: See saved progress including matches played, matches won, personal best score, average rally length, total rallies, and best win details.
- **Reset Progress**: Clear saved match history and reset personal bests and totals.
- **Quit**: Close the game.

## Difficulty Menu

In the difficulty menu, use `W` / `S` or `Up` / `Down` to move between options.

- Press `Enter` to confirm the selected difficulty.
- Press `Esc` to return to the main menu without changing difficulty.

Each difficulty adjusts ball speed, opponent reaction time, and accuracy.

## Match Controls

During a match, use the following controls:

- `W` / `S` or `Up` / `Down`: Move your paddle up and down.
- `Esc`: Pause the game or return to the menu when paused.
- `R`: Restart the current match from the beginning when paused or after the match ends.
- `Enter` / `Space`: Confirm menu choices and resume from pause.

## Pause / Game Over

- Press `Esc` during play to pause the match.
- When paused, press `Enter` to resume, `R` to restart, or `Esc` to return to the main menu.
- After a match ends, press `R` to play again or `Enter` / `Esc` to go back to the menu.

## Persistence and Stats

The game saves progress to disk automatically in `tennis_save.json` inside the application base directory.

Saved data includes:

- Match history
- Personal best score
- Total rallies played
- Matches played and won
- Average rally length
- Best win summary

## Build & Run

From the repository root, run:

```bash
dotnet run
```

The project targets `.NET 10` and uses the existing entry point in `Program.cs`.

## Notes

- The game uses SDL via Silk.NET for rendering and input.
- If `Assets/PixelFont.json` is present, the game uses that bitmap font for on-screen text.
- The window title updates with the current game phase and personal best score.
