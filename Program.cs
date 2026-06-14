using System;
using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    private const int WindowWidth = 800;
    private const int WindowHeight = 800;
    private const float UpdatesPerSecond = 10f;

    public static unsafe void Main() 
    {
        var sdl = new Sdl(new SdlContext());

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | 
                                     Sdl.InitGamecontroller | Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        window = (IntPtr)sdl.CreateWindow(
            "Snake - The Adventure",
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            WindowWidth,
            WindowHeight,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
        );

        if (window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            throw ex ?? new Exception("Failed to create window.");
        }

        IntPtr renderer;
        renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            throw ex ?? new Exception("Failed to create renderer.");
        }
        
        sdl.RenderSetVSync((Renderer*)renderer, 1);

        var gameLogic = new GameLogic();
        var inputLogic = new InputLogic();
        var gameRenderer = new GameRenderer(sdl, renderer, WindowWidth, WindowHeight);

        var timer = new Stopwatch();
        timer.Start();
        float timeSinceLastUpdate = 0f;

        var ev = new Event();
        bool quit = false;

        //AI-generated
        bool gameWasOver = false;
        //AI-generated 

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    inputLogic.ProcessKeyBord(ev, gameLogic);
                    gameWasOver = false;
                }

                if (ev.Type == (uint)EventType.Windowevent && ev.Window.Event == (byte)WindowEventID.Close)
                {
                    quit = true;
                }
            }

            var elapsed = timer.Elapsed.TotalSeconds;
            timer.Restart();
            timeSinceLastUpdate += (float)elapsed;

            float updateDelta = 1f / UpdatesPerSecond;
            while (timeSinceLastUpdate >= updateDelta)
            {
                gameLogic.UpdateGame();
                timeSinceLastUpdate -= updateDelta;
            }

            //AI-generated
            if ((gameLogic.CurrentState == GameState.GameOver || gameLogic.CurrentState == GameState.Victory) && !gameWasOver)
            {
                gameWasOver = true;
                bool isVictory = gameLogic.CurrentState == GameState.Victory;

                using ScoreWindow scoreWindow = new ScoreWindow(sdl, gameLogic.Score, gameLogic.BestScore, isVictory);
                scoreWindow.Show();

                timeSinceLastUpdate = 0f;
                timer.Restart();
                gameLogic.RestartGame(); 
            }
            //AI-generated

            gameRenderer.Render(gameLogic);
        }

        gameRenderer.Dispose();
        sdl.DestroyWindow((Window*)window);
        sdl.Quit();
    }
}