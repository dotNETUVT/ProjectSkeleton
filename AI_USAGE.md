# AI Usage Disclosure

This file documents how AI tools were used while building this project, as required by the
assignment.

## Tools used
Used Claude Code (Opus 4.8) to draft what necessary files the project should have, helped me fix compiler errors, and generate some marked chunks of the code.
I did not use Copilot, Cursor, ChatGPT, or any asset generators. The only "asset" in the
game is the pixel font, which is plain C# data, not a generated image/sound/font file.

## How I worked
- Using the help of the drafted structure, i started on writing the files.
- Used AI where the documentaion felt unclear to me(for exta explanations) or i encountered bugs i needed to have fixed or generating tables.
- I produced the gameplay screenshot.

## Authorship breakdown

### Files I authored / substantially rewrote (mine)
Files authored by me, in some of them there are small chunks of AI used to fixed spots where i kept getting erorrs.

- `Game/Grid.cs`
- `Game/TablaJoc.cs`
- `Game/ScoreStore.cs`
- `Game/Tetromino.cs`
- `Game/TetrisGame.cs`
- `Rendering/PixelFont.cs` - used AI to fix the table
- `Rendering/IRenderer.cs`

### Fully AI-generated/altered files files

- `Program.cs` — as it was already included in the project, used AI to modify it so it would compile.
- `Rendering/GameView.cs` - mostly AI written with some personal tweaks.
- `README.md` - to make a comprehensive and easy to read file which i then truncated to keep it short and to the point.
- `Rendering/GameRenderer.cs`

### Skeleton files (not written by me, came with ProjectSkeleton)
- `KeyCodes.cs`, `MouseButton.cs`, `SdlContext.cs`, the original `Program.cs` scaffold and the
  `.csproj`.

