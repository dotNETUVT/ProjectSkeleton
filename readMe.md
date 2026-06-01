# NeonRider
### ==== Game overview ====

>Ride a bike and avoid obstacles in this pseudo 3d synthwave bike racing game. 
Collect coins and avoid palm trees.
Aim for a high score!




![demo animation](./Assets/demo.gif)

## Controls: 

Menu select: Up/Down arrow keys

Steer bike: Left/Right arrow keys

Start game: Enter key

Quit: Esc key

## Recommended OS: Windows 11. 
Linux/MacOS has no audio support.


### ==== Project structure ====

Key files:
- Program.cs		-> Main loop
- GameLogic.cs		-> Frame processing, resetting
- GameRenderer.cs	-> Rendering the background, grid, player, objects and textures

Other files:
- InputLogic.cs		-> Checks arrow keys, enter key and escape key
- AnimatedConfig.cs	-> For spinning coins. Maps to json file
- BikeConfig.cs		-> For player character. Maps to json file
- AudioEngine.cs    -> Handles music and sound effects

Files essentially unchanged from labs:
- KeyCodes.cs 
- MouseButton.cs
- GameWindow.cs
- SdlContext.cs

### ==== Run instructions ====
1. Install .NET SDK 10
2. Navigate to project folder
3. Open a terminal and run the following command
4. dotnet run


### ==== AI usage summary ====

Google Gemini was used to help by discussing the code and giving indications. 
ChatGPT was used to provide GIMP shortcuts.

### ==== Asset sources ====

- Bike https://www.youtube.com/watch?v=1hsVWbcnEyc
- Coin https://www.youtube.com/watch?v=jxpE3-DeAMY
- Palm tree https://www.freeiconspng.com/img/31881
- Coin sfx https://www.myinstants.com/en/instant/super-mario-world-coin-20979/
- Crash sfx https://pixabay.com/sound-effects/film-special-effects-explosion-42132/
- Music https://www.zophar.net/music/nintendo-snes-spc/super-mario-kart
- Menu music https://www.101soundboards.com/sounds/24323535-silent-hill-4-menu
