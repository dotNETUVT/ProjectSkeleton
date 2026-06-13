using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    // Synchronous Main so every SDL call stays on the same thread.
    // High-score loading is still async inside HighScoreManager — we only block
    // here for that one fast file read before the loop starts.
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        int sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
            throw new GameException("Failed to initialise SDL.");

        const int WindowWidth  = 800;
        const int WindowHeight = 640;  // 16 rows * 40 px

        IntPtr windowPtr;
        unsafe
        {
            windowPtr = (IntPtr)sdl.CreateWindow(
                "Snake",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                WindowWidth, WindowHeight,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

            if (windowPtr == IntPtr.Zero)
                throw new GameException("Failed to create window.");
        }

        IntPtr rendererPtr;
        unsafe
        {
            rendererPtr = (IntPtr)sdl.CreateRenderer(
                (Window*)windowPtr, -1,
                (uint)RendererFlags.Accelerated);

            if (rendererPtr == IntPtr.Zero)
                throw new GameException("Failed to create renderer.");

            sdl.RenderSetVSync((Renderer*)rendererPtr, 1);
        }

        int highScore;
        {
            using var tempManager = new HighScoreManager("highscore.json");
            highScore = tempManager.LoadHighScoreAsync().GetAwaiter().GetResult();
        }

        using var sdlRenderer = new SdlRenderer(sdl, rendererPtr, windowPtr, WindowWidth, WindowHeight);

        // Show registration screen; loop handles Home→re-register and Restart→same profile
        var regScreen = new RegistrationScreen(sdl, sdlRenderer);
        PlayerProfile? profile = regScreen.Run();

        while (profile is not null)
        {
            GameResult result = RunGameLoop(sdl, sdlRenderer, highScore, profile);

            if (result == GameResult.Home)
            {
                // Back to registration
                profile = regScreen.Run();
            }
            else if (result == GameResult.Restart)
            {
                // Same profile, play again
            }
            else
            {
                // Window was closed
                break;
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)rendererPtr);
            sdl.DestroyWindow((Window*)windowPtr);
        }
        sdl.Quit();
    }

    private static GameResult RunGameLoop(Sdl sdl, SdlRenderer sdlRenderer,
                                          int highScore, PlayerProfile profile)
    {
        using var game  = new Game(sdlRenderer, highScore, profile);
        var       timer = new Stopwatch();
        timer.Start();

        var  ev   = new Event();
        bool quit = false;

        while (!quit)
        {
            Direction? inputDirection = null;

            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    var key = (KeyCode)ev.Key.Keysym.Scancode;

                    inputDirection = key switch
                    {
                        KeyCode.Up    or KeyCode.W => Direction.Up,
                        KeyCode.Down  or KeyCode.S => Direction.Down,
                        KeyCode.Left  or KeyCode.A => Direction.Left,
                        KeyCode.Right or KeyCode.D => Direction.Right,
                        _                          => inputDirection
                    };

                    if (key == KeyCode.Escape)
                        quit = true;
                }

                if (ev.Type == (uint)EventType.Mousebuttondown)
                {
                    int mx = ev.Button.X;
                    int my = ev.Button.Y;
                    game.HandleMouseClick(mx, my);

                    if (game.Result != GameResult.None)
                        return game.Result;
                }
            }

            TimeSpan elapsed = timer.Elapsed;
            timer.Restart();

            game.HandleInput(inputDirection);
            game.Update(elapsed);
            game.Render();
        }

        return GameResult.None;
    }
}
