# AI Usage Disclosure — Snake Game
**Author:** Alina Rosoga

## Tools used

| Tool | Version | How used |
|------|---------|----------|
| Claude | Sonnet 4.6 | Conversational coding assistant — discussed SDL2 API patterns, suggested implementations for low-level wrapper code and utility classes |

## How AI was used

Claude was used as a conversational assistant to:
- Draft low-level SDL2 wrapper boilerplate (`SdlRenderer.cs`)
- Draft async file I/O patterns for score persistence (`HighScoreManager.cs`)
- Suggest the `ToDelta` pattern-matching switch in `Direction.cs`
- Draft the LINQ free-cell enumeration in `Food.Respawn`
- Draft the pixel-font glyph dictionary and rendering loop in `PixelFont.cs`

All game logic — collision detection, direction buffering, sub-tick interpolation, speed progression, wrap-around walls, win/lose state machine, registration screen, post-death menu — was designed and written by the author. The author understands every line of code in the repository.

## Fully or substantially AI-generated regions

Marked with `// AI-generated` … `// end AI-generated` in the source:

| File | Region | Lines (approx.) |
|------|--------|----------------|
| `SdlRenderer.cs` | Entire file (unsafe SDL pointer wrapper, IDisposable) | 101 |
| `HighScoreManager.cs` | Entire file (async JSON load/save, IDisposable) | 64 |
| `Direction.cs` | `ToDelta()` method (pattern-matching switch) | 12 |
| `Food.cs` | `Respawn()` method (LINQ free-cell enumeration) | 15 |
| `PixelFont.cs` | Entire file (5×7 glyph dictionary + DrawText loop) | 88 |

**Estimated AI-generated lines: ~280 out of ~1617 total C# lines (~17 %).**
