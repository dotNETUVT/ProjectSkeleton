# AI Usage

## Tools

- GitHub Copilot: GPT-4o
  - used for chat-based code suggestions, describing desired behaviour and obtaining code snippets for 
    implementing it
- Claude Sonnet 4.6
  - used for code review, debugging and understanding AI-generated code snippets

## AI-generated regions

The `// AI-generated` / `// end AI-generated` delimiters in the source files mark the specific regions. For reference, the marked regions are:

### `BreakoutGame.cs`

- `CreateBricks()` - brick grid layout
- `HandleWallCollisions()`, `HandlePaddleCollision()`, `HandleBrickCollisions()`, `BounceBallFrom()` - 
  full physics and collision block
- `FillRect()` - SDL rectangle filling
- `RectF.Intersects()` - overlapping logic

### `Program.cs`

- Escape-key quit logic and `game.HandleEvent(ev)` call in the `Keydown` case
- `game.Update(...)` and `game.Render(...)` calls in the render loop
- `sdl.DestroyRenderer(...)` call in the cleanup block
