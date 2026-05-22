using Silk.NET.Core;
using Silk.NET.SDL;
using System;

namespace NeonRider;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());
        sdl.Init(Sdl.InitVideo | Sdl.InitEvents);
        using var audioEngine = new AudioEngine();

        var gameWindow = new GameWindow(sdl);
        var gameRenderer = new GameRenderer(sdl, gameWindow);
        var gameLogic = new GameLogic(audioEngine);
        var inputLogic = new InputLogic(sdl);

        audioEngine.PlayMusic("assets/menu.mp3");

        bool quit = false;

        while (!quit)
        {
            quit = inputLogic.ProcessInput();
            if (quit) break;

            if (gameLogic.CurrentState == GameState.GameOver && inputLogic.IsEnterPressed)
            {
                gameLogic.Reset();
            }

            if (inputLogic.IsEscapePressed)
            {
                quit = true;
                break;
            }

            gameLogic.ProcessFrame(inputLogic);

            // We start rendering the grid from the start to have it in the menu background
            gameRenderer.RenderGrid(gameLogic.ScrollOffset, gameLogic.PlayerX);

            // Branch start screen / game
            if (gameLogic.CurrentState == GameState.StartScreen)
            {
                gameRenderer.RenderStartScreen(gameLogic.SelectedDifficulty);
                gameRenderer.RenderPresent();
            }
            else
            {
                gameRenderer.RenderObjects(gameLogic.Obstacles, gameLogic.PlayerX, gameLogic.CurrentState);
                gameRenderer.RenderPlayer(gameLogic.BikeState);

                // Either UI stats / game over screen, not both
                if (gameLogic.CurrentState == GameState.GameOver)
                {
                    gameRenderer.RenderGameOverScreen(gameLogic.DistanceTraveled, gameLogic.HighScore);
                }
                else
                {
                    gameRenderer.RenderUI(gameLogic._speed, gameLogic.DistanceTraveled, gameLogic.HighScore, gameLogic.CurrentState);
                }

                gameRenderer.RenderPresent();
            }

        }

        gameWindow.Destroy();
        sdl.Quit();
    }
}