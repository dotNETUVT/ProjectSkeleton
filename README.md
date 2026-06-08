# F1 Pit Lane Dodge

F1 Pit Lane Dodge is a top-down racing survival game where you pilot an F1 car down a track for 60 seconds, weaving through oncoming obstacle cars and collecting yellow DRS boosts for bonus points while the traffic gets faster as you progress.

## Build and Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run
```

## Controls

| Action | Keys |
|--------|------|
| Move left / right | A / D or Arrow keys |
| Accelerate | W or Up arrow |
| Brake | S or Down arrow |
| Start game | Enter or Space |
| Restart after game over | R |
| Quit | Escape |

## Win / Lose

Survive the full 60-second race to win. You start with 3 lives — each collision with an obstacle costs one. Lose all three and it's game over.

## High Score

Your score is saved to `highscore.json` in the game directory at the end of each run. It persists between sessions and is shown in the window title bar throughout the race.
