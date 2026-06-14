using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        using var sdlContext = new SdlContext();
        var sdl = new Sdl(sdlContext);

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        IntPtr rendererPtr;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Snake",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                Game.Cols * GameRenderer.CellSize, Game.Rows * GameRenderer.CellSize,
                (uint)WindowFlags.Shown);

            if (window == IntPtr.Zero)
            {
                var error = sdl.GetErrorAsException();
                throw error ?? new Exception("Failed to create window.");
            }

            rendererPtr = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)rendererPtr, 1);
        }

        if (rendererPtr == IntPtr.Zero)
        {
            var error = sdl.GetErrorAsException();
            throw error ?? new Exception("Failed to create renderer.");
        }

        var renderer = new GameRenderer(sdl, rendererPtr);
        var game = new Game();

        var timer = Stopwatch.StartNew();
        var ev = new Event();
        bool quit = false;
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
                    var key = (KeyCode)ev.Key.Keysym.Scancode;
                    if (key == KeyCode.Escape)
                    {
                        quit = true;
                        break;
                    }

                    game.OnKey(key);
                }
            }

            double elapsedSeconds = timer.Elapsed.TotalSeconds;
            timer.Restart();

            game.Update(elapsedSeconds);
            game.Draw(renderer);
        }

        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }

}
