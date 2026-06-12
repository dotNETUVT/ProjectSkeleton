# AI Usage

Tools used:

- OpenAI GPT-5 Codex in the Codex desktop app.

How AI was used:

- Helped choose a small SDL-based game idea that follows the lab structure.
- Suggested an initial project structure with separate window, renderer, input, game logic, object, and persistence classes.
- Generated some technical SDL wrapper/rendering code and small support regions.
- Helped debug build errors and adjust the window/map rendering size.

Student-written:

- Game map layout and most gameplay object files.
- Player movement, tile rules, pickup rules, win/lose rules, HUD, and map rendering in `GameLogic.cs`.
- Input handling and persistence code were reviewed/rewritten after the first generated draft.

Fully AI-generated files:

- `GameWindow.cs`
- `GameRenderer.cs`
- `GameEntity.cs`

AI-generated regions:

- `GameLogic.cs`, lines 1-36: fields, constructor, `Map` property, and `InitializeAsync`.
- `GameLogic.cs`, lines 58-62: empty `ProcessFrame` method.
- `GameLogic.cs`, lines 103-125: `IsEnemyAt` and `RenderFrame`.
- `GameLogic.cs`, lines 200-211: high-score saving helper.

No images, sounds, fonts, or other external assets were used.
