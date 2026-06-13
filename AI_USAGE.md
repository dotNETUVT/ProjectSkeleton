# AI Usage Disclosure

This document describes how I used AI assistance during the development of this project, in accordance with course transparency requirements.

## What I did myself

I designed the overall game concept and mechanics: the grid layout, how ants should behave, the scoring system, and the wave progression rules. I made all the key architectural decisions — splitting the game logic into separate classes (`GridManager`, `GameManager`, `Ant`, `BFS`), choosing which responsibilities belong where, and deciding on the `IUpdatable` interface to decouple the update loop from concrete types.

I identified and reasoned through the main technical challenges:
- Recognising that WinForms would not run on Linux and deciding to switch to SDL2
- Spotting the gameplay bug where the wall validation checked active ant positions instead of the spawn-to-goal path, which made it impossible to trap the last ant in a wave
- Deciding to remove the two-project structure and merge everything into a single project for simplicity

I also wrote the BFS pathfinding logic, the ant movement logic, and the grid toggle/validation flow based on my own understanding of the algorithms from coursework.

## Where I used AI

I used an AI assistant (Claude) as a coding aid for parts I was less confident about:

- **SDL2 boilerplate** — setting up the Silk.NET SDL2 bindings, the render loop structure, loading PNG textures via `StbImageSharp`, and the correct pixel format constants for uploading image data to the GPU. This is low-level platform code I had not worked with before.
- **Time-based ticking** — replacing `System.Windows.Forms.Timer` with the `Stopwatch` + `TimeSpan` accumulator pattern to make the game loop cross-platform.
- **Build configuration** — fixing the `.csproj` and `.sln` files when switching from `net10.0-windows` to `net10.0`, and resolving issues with the AntFarm subfolder being picked up by the main project's SDK glob.
- **Package selection** — finding a suitable PNG loading library (`StbImageSharp`) that is free, cross-platform, and has no native dependencies beyond SDL2 itself.

## Summary

The game design, class structure, core algorithms, and all major decisions are my own work. I used AI to accelerate the parts that were primarily technical boilerplate or platform-specific configuration, and to help debug build errors faster than I could have done alone. All AI-generated code was reviewed and understood by me before being included in the project.
