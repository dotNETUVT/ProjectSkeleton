### Game Description
"Apple Catcher" is a 2D arcade game where the player controls a basket to catch falling apples. The goal is to catch 20 apples to win the game. If the player misses 3 apples, the game is over. It features a progress bar for the score, a visual lives indicator, and a particle-based fireworks display upon winning.

### Build & Run Instructions
No external assets or game engines are required. Everything is drawn using raw SDL primitive shapes.
To run the game, simply open a terminal in the project root and execute:
`dotnet run`

### AI Usage Summary
- **Tool Used:** Gemini 2.5 Flash
- **How it was used:** - Chat-based code suggestions to adapt the `ProjectSkeleton` into a playable 2D game.
  - Rubber-ducking to architect the game loop, implement raw SDL rendering using `Silk.NET`, and ensure OOP principles (Inheritance, Pattern Matching) were correctly applied.
  - Generating the logic for collision detection (AABB) and UI rendering (score bar, lives).
  - **Troubleshooting and debugging specific compilation errors:**
    - Fixing syntax errors caused by malformed class enclosures (`CS1002`, `CS1513`).
    - Resolving duplicate definition errors for `SdlContext` and `KeyCode` (`CS0101`, `CS0111`) by cleaning up redundant code blocks.
    - Fixing missing type references for collision bounding boxes (`CS0246`) by properly importing and implementing `Rectangle<int>` from `Silk.NET.Maths`.
