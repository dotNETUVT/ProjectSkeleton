# AI Usage Disclosure

## Tools used

- **Claude (Anthropic), Opus 4.8** — used via Claude Code as an agentic coding assistant
  (scaffolding, debugging, and explaining the code so I could review and rewrite it).

## How each tool was used

- **Writing code:** Claude Code helped write parts of the project and wrote the rendering / UI
  layer in full (the files marked `// AI-generated` below).
- **Debugging:** Claude Code helped find and fix bugs, including a native SDL crash on startup.

## Files that are fully AI-generated

The rendering / UI layer is AI-generated and marked inline with `// AI-generated` …
`// end AI-generated`:

- `Rendering/BitmapFont.cs`
- `Rendering/SdlRenderer.cs`
- `Rendering/AssetLoader.cs`
- `Rendering/IRenderer.cs`
- `Rendering/Rgba.cs`