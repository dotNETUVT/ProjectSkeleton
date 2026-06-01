# AI Usage Disclosure

## Tools Used

- **Claude Sonnet 4.6** (Anthropic) — chat-based code suggestions and guidance

## How I Used It

Used Claude as a pair-programming assistant via chat. I described what each component should do, reviewed the suggestions, adapted them to my own style, and asked clarifying questions about every concept before moving on. All code except for `rendering/SdlWrapper.cs` and a function inside `src/ScoreRepository.cs` was typed manually by me and filtered by my own judgement.

## Fully AI-Generated Regions

- `rendering/SdlWrapper.cs` — fully AI-generated, marked with `// AI-generated` comment. The file is basically a low-level boilerplate that requires knowledge of the specific Silk.NET API surface rather than game logic or design decisions. I reviewed and understand every method in the file.

## Notes

The AI explained concepts (soft/hard ace logic, Fisher-Yates shuffle, IDisposable pattern) but the implementation decisions and structure were mine.