# AI Usage

Tool used Chatgpt (via web)

## What I used AI for

### SDL2 P/Invoke for file loading
Silk.NET's SDL wrapper doesn't expose `SDL_RWFromFile`, which is needed to load BMP textures from disk. I asked gpt how to call it directly via P/Invoke. The resulting code in `SdlRenderer.cs` (`[DllImport("SDL2", EntryPoint = "SDL_RWFromFile")]`) is AI-generated — I wouldn't have known the correct calling convention and marshalling without help.

### Generic EntityManager
The `EntityManager<T> where T : IEntity` class was suggested by AI as a clean way to avoid duplicating list management code across obstacles, bats, and projectiles. I understood the pattern and adapted it, but the initial structure came from gpt.

### Bitmap font rendering
The character atlas indexing math in `SdlRenderer.DrawText` (mapping ASCII codes to row/column in the font PNG) was written with AI help. The logic is straightforward once you see it, but I wouldn't have gotten the offsets right on the first try.

### async/await in ScoreRepository
I knew I needed async file I/O but wasn't sure about the correct pattern for `await using` with `JsonSerializer.SerializeAsync`. gpt wrote the initial version; I reviewed and kept it.

## What I wrote myself

- The game state machine (`PawsAndPerilGame.cs`) — all the transitions, update logic, and draw calls
- Bat swooping behaviour (`Bat.cs`) — the horizontal tracking toward the player
- Wave escalation logic (`EnemyManager.cs`) — count and speed scaling over time
- All collision detection — the `Intersects` helper on each entity
- Score tracking and win/lose conditions
- The overall architecture decisions (what classes to make, how they relate)
