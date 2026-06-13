# AI Usage Disclosure

## Tools Used

- **Claude Sonnet 4.6** (claude.ai) — used for specific technical suggestions during development

## How I Used It

I consulted Claude for a few isolated technical problems where generating the code by hand would have been extremely tedious or required specialized math knowledge:

- Generating the 5×7 pixel-font bitmask table (43 rows of binary constants)
- Suggesting the EaseOutBack easing formula for the cell pop-in animation
- The `DrawGem` diamond gradient and shine math
- The `DrawBomb` + `FillCircle` geometry helpers
- The async JSON load/save boilerplate for `ScoreManager`

All game logic, event handling, rendering pipeline, UI layout, scoring system, difficulty configuration, and leaderboard display were written by me (Andrei Vitan) and refined through testing.

## AI-Generated Regions

All AI-generated code is marked inline with `// [AI-generated start]` / `// [AI-generated end]` comments:

| File | Region | Lines |
|------|---------|-------|
| `GameRenderer.cs` | `EaseOutBack` easing function | ~5 |
| `GameRenderer.cs` | `DrawGem` gradient + shine | ~27 |
| `GameRenderer.cs` | `DrawBomb` + `FillCircle` | ~24 |
| `GameRenderer.cs` | `Font` bitmask dictionary | ~43 |
| `ScoreManager.cs` | `LoadAsync` + `SaveAsync` | ~22 |

**Total AI-generated: ~121 lines out of ~916 source lines ≈ 13%**

The remaining ~87% is my own work.
