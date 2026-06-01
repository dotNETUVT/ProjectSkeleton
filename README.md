# Blackjack

A classic Blackjack game built with C# and .NET 10, rendered using Silk.NET/SDL2.

## Build & Run

```bash
dotnet build
dotnet run
```

## How to Play

- **UP/DOWN arrows** — adjust your bet
- **ENTER** — confirm bet / next round
- **H** — Hit
- **S** — Stand
- **D** — Double down
- **T** — Split (when dealt a pair)
- **ESC** — quit

## Game Rules

Standard Blackjack rules. Dealer hits until 17. Blackjack pays 2.5x. Your chip balance and high score are saved between sessions in `save.json`.

## Win/Lose

- Beat the dealer's hand without going over 21 to win
- Go over 21 and you bust
- Run out of chips and it's game over

## AI Usage

See `AI_USAGE.md`.