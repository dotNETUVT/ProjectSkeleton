ARTIFICIAL INTELLIGENCE USAGE DECLARATION
Gemini (Model 1.5 Pro / Flash)

I planned and designed the game logic and all the functions by myself. 
I only used AI as an assistant after having the main idea clear. 
I used it to check if I was missing any important function, to fix compiler errors, and to learn how to use some specific libraries that I didn't know.

Specific parts where I used AI:

1. In `MinesweeperBoard.InitializeBoard`: I used AI here because I knew how I wanted to place the mines, but I didn't know the exact syntax to use the `Random` function in C#.
2. In `MinesweeperBoard.RevealCell`:I needed help with the recursive logic to open empty cells automatically when there are no mines nearby.
3. In Program.cs the part of `LoadTexture`: I used AI to understand how to load a `.png` file using `Bitmap` and convert it into an SDL texture using pointers (`void*`). AI also helped me generate the sprite images for the game.
    Also , in the rendering loops because I didn't know how SDL draws things on the screen frame by frame (`RenderClear`, creating rectangles for coordinates, and `RenderPresent`).
4. Additionally, I had a lot of problems when loading the images, and Gemini helped me find the solution.
