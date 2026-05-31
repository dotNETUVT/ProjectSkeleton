# Generative AI usage disclaimer

## Models used

During the development process I used `Gemini 3.5 Flash` (in both *Standard* and *Extended* thinking levels). It was used only via the chat interface to ask questions about C# and SDL. It also came up with the suggestion to use *StbImageSharp* for importing png files. Many parts of the code are inpired by code snippets in the chat, but that mostly boiled down to looking at what functions it used, reading those docs then reimplementing the function with my own structure / style.

I also used `GPT-5 mini` through *Github Copilot* to debug an error with including the font assets, since it's integrated into Visual Studio. However, autocompletions were disabled.

## Fully / mostly generated regions

1. The classes used for JSON parsing in `TextRenderer.cs`.
2. The `GetSavePath()` function in `PersistentState.cs`.
