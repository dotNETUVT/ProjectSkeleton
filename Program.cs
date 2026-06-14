using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    private const int WindowWidth = 800;
    private const int WindowHeight = 800;

    public static async Task Main()
    {
        var highScores = new HighScoreStore("high-score.txt");
        using var audio = new GameAudio(Path.Combine(AppContext.BaseDirectory, "Assets", "Audio"));
        var finalHighScore = Run(await highScores.LoadAsync(), audio);
        await highScores.SaveAsync(finalHighScore);
    }

    private static int Run(int highScore, GameAudio audio)
    {
        using var nativeContext = new SdlContext();
        var sdl = new Sdl(nativeContext);

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Chicken Cadets",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                WindowWidth,
                WindowHeight,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );
        }

        if (window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create window.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create renderer.");
        }

        var game = new ChickenCadetsGame(highScore, audio);
        var input = new PlayerInput();
        var timer = Stopwatch.StartNew();
        var ev = new Event();
        audio.StartBackgroundMusic();

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new ReadOnlySpan<byte>(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var quit = false;
        while (!quit)
        {
            input.BeginFrame();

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
                    input.Press(key);

                    if (key == KeyCode.Escape)
                    {
                        quit = true;
                    }
                }
            }

            input.ReadContinuousKeys(keyboardState);

            var elapsed = timer.Elapsed;
            timer.Restart();

            game.Update(elapsed.TotalSeconds, input);

            unsafe
            {
                var r = (Renderer*)renderer;
                var painter = new GamePainter(sdl, r, WindowWidth, WindowHeight);
                game.Render(painter);
                sdl.RenderPresent(r);
            }

            unsafe
            {
                sdl.SetWindowTitle(
                    (Window*)window,
                    $"Chicken Cadets | Score {game.Score} | Best {game.HighScore} | Level {game.Level}"
                );
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
        return game.HighScore;
    }
}
