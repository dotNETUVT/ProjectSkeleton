# AI usage disclosure

## Tools used

| Tool | Model / version (where known) | How it was used |
|------|-------------------------------|-----------------|
| **Cursor** | Agent mode — Auto + Composer | Agentic coding: implemented features from natural-language requests, edited multiple files, ran builds, and fixed integration issues. |
| **Cursor** | Ask mode — Auto + Composer| Chat-based review: checked the project against assignment requirements (game loop, win/lose, persistence, etc.) without editing code. |


### How each Cursor mode was used

- **Agentic coding (Agent mode):** Sprite rendering pipeline, bitmap score font, high-score persistence, and wiring those systems into `Game`, `Pacman`, and `Enemy`. The agent proposed full files or blocks and I reviewed the changes.
- **Chat-based suggestions (Ask mode):** Rubric checklist against assignment requirements; explanation of the skeleton project.
- **Autocomplete:** Not relied on heavily; most AI-assisted code came from explicit Agent/Ask requests.
- **Asset generation:** Not used. The sprite sheet (`Assets/Standard sprites upd.png`) is an existing image asset, not AI-generated.
- **Rubber-ducking:** Used Ask mode to sanity-check whether the submission met structural requirements.

## Files or regions that are fully AI-generated

Entire files (generated as complete blocks):

| File | Description |
|------|-------------|
| `SpriteSheet.cs` | Loads PNG via StbImageSharp, applies color-key transparency, draws sprite regions with SDL. |
| `SpriteAnimation.cs` | Frame timer and index for sprite animations. |
| `CharacterSpriteFrames.cs` | Source rectangles and draw size for player / enemy sprites on the sheet. |

Partial files (only the marked regions are fully AI-generated):

| File | Region | Description |
|------|--------|-------------|
| `BitmapFont.cs` | `DigitRows` / `LetterRows` glyph tables (between `// AI-generated` markers) | 5×7 bitmap data for score and “HIGH SCORE” text. |
| `CircleCharacter.cs` | `SweepAxis` method (between `// AI-generated` markers) | Sub-pixel axis sweep for wall collision while moving. |