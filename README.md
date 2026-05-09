# Paws & Peril

A cat-themed 2D survival game built in C# with MonoGame 3.8.

**Student:** Celia Bustea

---

## How to Run

```bash
# Restore dependencies
dotnet restore

# Run the game
dotnet run --project src/CatGame
```

Requires .NET 8 SDK. On Apple Silicon (arm64) the MonoGame content pipeline native libs are x86-only, so assets are loaded at runtime via `Texture2D.FromStream` instead of the content pipeline.

---

## How to Play

| Key | Action |
|-----|--------|
| A / ← | Move cat left |
| D / → | Move cat right |
| Z / Left Ctrl | Shoot yarn ball upward |
| ↑ / ↓ | Navigate menus |
| Enter / Space | Confirm menu selection |

---

## What the Game Does (PR 1)

- **Player** — a cat sprite that moves left and right along the bottom of the screen
- **Falling obstacles** — yarn balls, droplets, and cucumbers fall from the top; touching one ends the game
- **Bat enemies** — animated bats (4-frame sprite sheet) slowly descend from the top; each bat has 3 HP shown as a colour-coded bar (green → yellow → red). Shoot a bat 3 times to kill it; if it reaches the player it's game over
- **Projectile system** — player fires yarn balls upward with a short cooldown; projectiles expire when they leave the screen
- **Difficulty escalation** — obstacle spawn rate increases every 15 seconds after the 30-second mark; new bats spawn every 6 seconds
- **Main menu** — title screen with Start / Quit
- **Game over screen** — shows survival time and options to retry or return to menu
- **Bitmap font** — text rendered from a runtime-generated PNG atlas (no content pipeline font processing required)
- **Cat Facts API** — planned for PR 2

---

## Architecture

```
src/CatGame/
├── CatGameMain.cs          # Root Game class, state machine, update/draw loop
├── GameConfig.cs           # All numeric constants in one place
├── GameState.cs            # Enum: MainMenu | Playing | GameOver
├── Components/
│   ├── Player.cs           # Movement, boundary clamping, rendering
│   ├── Bat.cs              # Enemy with HP, animation, HP bar
│   ├── Projectile.cs       # Upward-moving yarn ball
│   ├── Obstacle.cs         # Single falling obstacle
│   ├── ObstacleManager.cs  # Spawning, escalation, removal
│   ├── InputHandler.cs     # Keyboard → game actions
│   └── BitmapFont.cs       # Runtime text rendering from PNG atlas
├── Models/
│   └── ObstacleType.cs     # Enum: CursedYarnBall | ForbiddenSplashDroplet | AirborneCucumber
└── Content/
    └── Sprites/            # PNG assets loaded at runtime
```

---

## Planned for PR 2

- More projectile types and player power-ups
- Additional enemy types beyond bats
- Nicer scrolling background
- Score counter
- Cat Facts API integration on game over screen
