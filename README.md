# Paws And Peril

A cat survival game built in C# on top of the [ProjectSkeleton](https://github.com/dotNETUVT/ProjectSkeleton) starter, using Silk.NET + SDL2 for rendering and input.

**Student:** Celia Bustea

---

## What the game is

You play as a cat at the bottom of the screen. Stuff falls from the top — yarn balls, droplets, cucumbers — and you have to dodge it. Bats also fly down and track your position, so you need to shoot them with yarn balls (Z key) before they reach you. Survive 60 seconds and you win. Get hit by anything and it's game over.

The bats get faster and spawn in bigger groups as time goes on, so the last 20 seconds are noticeably harder than the first.

---

## How to run

Requires .NET 10 SDK. Clone the repo, then:

```bash
dotnet run --project TheAdventure.csproj
```

High score is saved to `highscore.json` in the working directory between runs.

---

## Controls

| Key | Action |
|-----|--------|
| A / ← | Move left |
| D / → | Move right |
| Z / Left Ctrl | Shoot |
| ↑ / ↓ | Navigate menus |
| Enter / Space | Confirm |

---

## Project structure

```
TheAdventure.csproj     — entry point (skeleton project)
Program.cs              — SDL2 init, game loop
Game/
  PawsAndPerilGame.cs   — main game class, state machine, update/draw
  GameConfig.cs         — all numeric constants
  GameState.cs          — enum: MainMenu | Playing | GameOver | Win
  ScoreRepository.cs    — async high score persistence (JSON)
  Entities/
    IEntity.cs          — interface for all game objects
    Enemy.cs            — abstract base class with HP
    Bat.cs              — swooping bat enemy
    Obstacle.cs         — falling obstacle
    Projectile.cs       — player's yarn ball
    Player.cs           — the cat
  Managers/
    EntityManager.cs    — generic list manager with LINQ collision queries
    ObstacleManager.cs  — spawning + difficulty escalation
    EnemyManager.cs     — wave-based bat spawning, kill tracking
  Rendering/
    SdlRenderer.cs      — SDL2 wrapper (textures, rects, bitmap text)
Assets/                 — BMP sprites (converted from PNG at build time)
```

---

## C# features used

- **Interfaces** — `IEntity` implemented by all game objects
- **Inheritance** — `Enemy` base class, `Bat` extends it
- **Generics** — `EntityManager<T> where T : IEntity`
- **LINQ** — collision detection queries, kill counting, obstacle filtering
- **async/await** — `ScoreRepository.LoadAsync` / `SaveAsync`
- **IDisposable** — `SdlRenderer`, `ScoreRepository`, `PawsAndPerilGame`
- **Pattern matching** — obstacle type → texture name, bat HP → bar colour
- **Custom exceptions** — `GameException` for SDL init failures

---

## AI usage summary

I used GPT throughout this project. The parts where AI did most of the heavy lifting:

- The SDL2 P/Invoke for `SDL_RWFromFile` (not exposed by Silk.NET) — I didn't know the right incantation for that
- The `EntityManager<T>` generic class structure
- The bitmap font rendering logic (character atlas indexing math)
- Wiring up the `async/await` pattern in `ScoreRepository` correctly

I wrote and understood the game logic (state machine, collision checks, bat swooping, wave escalation, score tracking) and made all the design decisions. I can explain and modify any line in the repo.

Full details in [AI_USAGE.md](AI_USAGE.md).

---

## Screenshot

*(add a screenshot or GIF here before submitting the PR)*
