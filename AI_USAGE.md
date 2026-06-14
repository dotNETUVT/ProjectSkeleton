# AI usage disclosure

## Tools used

- **Claude Opus 4.7** (Anthropic), accessed through the **Cursor IDE**.

No other AI / code-generation services were used.

## How each tool was used

- **Claude Opus 4.7 (via Cursor – agent mode):** agentic coding. The model
  read files, ran the compiler, applied multi-file edits. Used for the initial
  project scaffolding, the design / visual elements of the game, debugging the SDL "Not Responding" threading bug.
- **Claude Opus 4.7 (via Cursor – chat mode):** rubber-ducking and
  chat-based code explanations

## Files / regions that are fully AI-generated

The following visual / design fragments were drafted by the model and
kept essentially as produced (only reviewed for correctness):

- `Game/Rendering/RgbColor.cs` 
- `Game/Rendering/BitmapFont.cs` 
- `Game/Entities/Bird.cs` – `OnRender` method that draws the bird
  from rectangles (body, belly, outline, animated wing, eye, pupil,
  beak), lines 70–106.
- `Game/Entities/Pipe.cs` – `OnRender`, `DrawPipeColumn` and
  `DrawPipeCap`, lines 48–76 (pipe trunk + cap with 3-tone cylinder
  shading).
- `Game/Entities/Cloud.cs` – `OnRender` method that draws each cloud
  from three overlapping rectangles, lines 31–39.
- `Game/Entities/Ground.cs` – `OnRender` method that draws the ground
  strip and the scrolling brown dashes, lines 35–46.
- `Game/GameApp.cs` – the UI layout in `RenderUi` and
  `DrawGameOverPanel`, lines 356–399 (text positions, font sizes,
  Game-Over panel dimensions and transparency).


