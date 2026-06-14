# AI Usage Disclosure

## Tools Used
- Gemini (Advanced Chat-based suggestions)

## How it was used
- **Chat-based code suggestions & debugging:**
- Used for refactoring the existing code to implement mandatory advanced C# features.
- **Resolving warnings and bugs:** Guided 
- assistance in resolving NullReferenceException warnings 
- (using the null-forgiving operator `!`) to strictly meet 
- the compiler warnings requirement.
- **UI and Rendering implementation:** Assisted in creating 
- the logic for the custom pixel font rendering and the UI 
- button state handling (pause/play button).

## Fully or partially AI-generated sections

The following files contain regions marked with `// AI-generated` and `// end AI-generated` tags:

* **`GameLogic.cs`**: Added the LINQ method `IsPositionOccupiedBySnake` 
* and null-forgiving operators for snake tail/head extraction to eliminate compiler warnings.
* **`GameRenderer.cs`**: The logic for rendering the pause button state (drawing text vs. drawing a stop square).
* **`PixelFont.cs`**: The `DrawText` and `DrawDigit` methods mapping custom matrix arrays to screen pixels.
* **`UiButton.cs`**: The class definition, bounds generation, and the `IsClicked` boundary detection logic.
* **`Program.cs`**: Instantiation of the `UiButton` and dependency injection setup.