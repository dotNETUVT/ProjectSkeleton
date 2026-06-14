# AI Usage

## Tools used

- **Claude Sonnet 4.6** (claude-sonnet-4-6) - primary tool, used throughout the project
- **GitHub Copilot** (autocomplete, inside VS Code) - occasional line completions

## How I used each one

For Claude Sonnet 4.6 I used it in a few different ways, not always the same:

- **Agentic coding** - I described what I wanted (e.g. "add high score persistence to disk using async/await and an interface") and let it write the full implementation, which I then read through and adjusted where it didn't fit exactly.
- **Chat-based code suggestions** - when I got stuck on something like how to properly implement IDisposable or how to structure a generic result type, I just asked directly and picked what made sense from the answer.
- **Autocomplete (via Copilot)** - mostly for repetitive stuff like glyph rows in PixelFont, or filling in switch cases I already knew the shape of.

So basically a mix, sometimes I knew exactly what I wanted and just asked for it, other times I explored options through conversation.

## Fully AI-generated regions

The following blocks are marked with `// AI-generated` / `// end AI-generated` comments in the source:

| File | What's in there |
|---|---|
| `PixelFont.cs` | the entire glyph dictionary (all 5x7 pixel patterns) and `DrawText` and `MeasureText` methods |
| `HighScoreRepository.cs` | `LoadHighScoreAsync`, `SaveHighScoreAsync`, `TryDeserialize` methods |
| `Program.cs` | the SDL render block (clearing screen, drawing snake, food, HUD, game-over overlay and buttons) |

Everything else, the game loop structure, input handling, `SnakeGame` update logic, collision detection, `Direction` enum, `Constants`, `GameResult<T>`, `GameException`, was written by me with AI used only for suggestions and rubber-ducking, not full generation.

## Approximate AI line percentage

Roughly **38-40%** of C# source lines fall inside the marked AI-generated blocks. The rest is hand-written or lightly AI-assisted (meaning I wrote it and AI suggested small completions or helped me fix something specific).
