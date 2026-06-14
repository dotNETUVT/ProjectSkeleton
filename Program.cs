using Silk.NET.SDL;
using System;
using System.Diagnostics;
using TheAdventure.Models;
using TheAdventure.Score;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        
        var sdl = new Sdl(new SdlContext());
        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

       
        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Snake Game 2D", 
                Sdl.WindowposCentered,
                Sdl.WindowposCentered, 
                1000, 
                800,
                (uint)WindowFlags.Shown
            );

            if (window == IntPtr.Zero) throw new Exception("Failed to create window.");
        }

      
        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            if (renderer == IntPtr.Zero) throw new Exception("Failed to create renderer.");
        }

        

        IHighScoreRepository highScoreRepo = new HighScoreRepository();

        var gameLogic = new GameLogic(highScoreRepo);
        
        // AI-generated
        var pauseButton = new UiButton(750, 10, 40, 40);
        // AI-generated

        var renderer2D = new GameRenderer(sdl, renderer, gameLogic, pauseButton);
        var inputLogic = new InputLogic(sdl, gameLogic, pauseButton);


       


        
        var timer = new Stopwatch();
        timer.Start();

        bool quit = false;

       
        while (!quit)
        {
            
            quit = inputLogic.ProcessInput();
              
            
            if (timer.ElapsedMilliseconds >= 150)
            {
                if (!gameLogic.IsGameOver && !gameLogic.IsPaused)
                {
                    
                    gameLogic.Move(gameLogic.CurrentDirection);
                }

                timer.Restart(); 
            }

            
            renderer2D.Render();
        }

        
        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }
}


