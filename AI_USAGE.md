# AI Usage

## Tools Used

- ChatGPT / Codex, GPT-5: agentic coding, code suggestions, debugging help, documentation help.
- AI asset/design assistance: used for ideas and assistance with simple visual/audio assets and their integration.

## How AI Was Used

AI was used as an assistant for parts of the implementation, especially for the more technical or repetitive sections:

- help designing the game structure around a game loop: input, update, render;
- suggestions for entity organization: player, enemies, bullets, eggs, power-ups;
- help with collision logic, level progression, score/high-score handling, and restart/victory/game-over states;
- help creating simple procedural/pixel-style visuals for the player ship, chickens, eggs, bullets, power-ups, score panel, and start/end screens;
- help adding and debugging audio playback for background music, bullet sound, and chicken kill sound;
- help writing small support classes such as high-score persistence and audio management;
- help with README text and this AI usage disclosure.

## Files or Regions Fully AI-Generated

The following parts are fully or almost fully AI-generated:

- `GameAudio.cs`: audio loading/playback support for background music and sound effects.
- The audio-related additions in `Program.cs`.
- The audio-related additions in `ChickenCadetsGame.cs`..

## Files or Regions Partially AI-Assisted

The following files include a mix of my work and AI-assisted suggestions:

- `ChickenCadetsGame.cs`: game state, level patterns, enemy movement, scoring, win/lose conditions, collision handling.
- `Entities.cs`: entity classes for player, enemies, bullets, eggs, power-ups, and rectangle collision checks.
- `GamePainter.cs`: procedural/pixel-style drawing for the ship, chickens, eggs, bullets, power-ups, text, score panel, and screens.
- `PlayerInput.cs`: keyboard input mapping and movement/shooting state.
- `HighScoreStore.cs`: save/load logic for the high score.
