# AI Usage Disclosure

- Tools used: Gemini (for idea brainstorming and code tweaking suggestions).
- How I used it: I asked the AI for help with game design decisions such as the menu flow, match state management, and how to persist score and statistics to disk. I also asked how to implement robust input handling for SDL/Silk.NET, how to structure the save/repository layer, and how to render on-screen text using a bitmap font.
- What the AI helped with:
  - Confirming that a `GameState` object is useful for tracking game phase, selected menu option, and temporary UI messages.
  - Using `async/await` for saving/loading and `switch` expressions for menu and phase updates.
  - Designing a simple AI opponent movement strategy and difficulty profile system.
- What I implemented and modified:
  - I authored the main gameplay loop and game flow in `TennisGame`, including menu navigation, countdown, match play, pause, and game over.
  - I implemented the actual match rules in `MatchState`, including paddle collisions, scoring, rally counts, and win/loss condition.
  - I wrote the rendering logic in `RenderContext` and `BitmapFont`, drawing the court, paddles, ball, menus, overlays, and stats.
  - I built and verified the persistence layer, including `GameData`, `MatchRecord`, and saving to `tennis_save.json`.
  - I reviewed and adapted every suggestion so the final code matches the existing project structure and my own implementation style.
- AI-generated content: No committed part is fully AI-generated. The AI provided guidance, but the code was manually written, tested, and modified by me.
