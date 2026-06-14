using System.Diagnostics;
using Silk.NET.SDL;
using HarvestRush.Data;
using HarvestRush.Game;
using HarvestRush.Rendering;

namespace HarvestRush;

public static class Program
{
    public static void Main()
    {
        // Keep a strong reference to the context for the whole run: its finalizer frees the
        // native SDL2 library, and an early GC of it would break later SDL calls.
        var sdlContext = new SdlContext();
        var sdl = new Sdl(sdlContext);

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window = CreateWindow(sdl);
        IntPtr renderer = CreateRenderer(sdl, window);

        string assetDir = Path.Combine(AppContext.BaseDirectory, "assets");
        string savePath = Path.Combine(AppContext.BaseDirectory, "highscore.json");

        using var assets = new AssetLoader(sdl, renderer, assetDir);
        using var save = new SaveManager(savePath);
        var gfx = new SdlRenderer(sdl, renderer, assets);
        var gameRenderer = new GameRenderer();
        var input = new InputHandler();

        // Load synchronously: awaiting here would resume the game loop on a different thread,
        // and SDL on Windows requires events and rendering on the window's creation thread.
        int highScore = save.LoadAsync().GetAwaiter().GetResult();
        var game = new GameState(save, highScore);

        RunLoop(sdl, gfx, gameRenderer, input, game);

        Destroy(sdl, window, renderer);
        sdl.Quit();
        GC.KeepAlive(sdlContext);
    }

    private static void RunLoop(Sdl sdl, SdlRenderer gfx, GameRenderer gameRenderer, InputHandler input, GameState game)
    {
        ReadOnlySpan<byte> keyboardState = GetKeyboardState(sdl);

        var ev = new Event();
        var timer = Stopwatch.StartNew();
        bool quit = false;

        while (!quit)
        {
            long frameStart = Stopwatch.GetTimestamp();

            while (sdl.PollEvent(ref ev) != 0)
            {
                var type = (EventType)ev.Type;
                if (type == EventType.Quit)
                {
                    quit = true;
                }
                else if (type == EventType.Keydown && ev.Key.Repeat == 0)
                {
                    input.HandleKeyDown(game, (KeyCode)ev.Key.Keysym.Scancode);
                }
                else if (type == EventType.Mousebuttondown)
                {
                    input.HandleMouseDown(game, (MouseButton)ev.Button.Button);
                }
            }

            TimeSpan elapsed = timer.Elapsed;
            timer.Restart();

            game.Update(elapsed, keyboardState);
            if (game.QuitRequested)
            {
                quit = true;
            }

            gfx.Clear(new Rgba(13, 17, 23));
            gameRenderer.Render(gfx, game);
            gfx.Present();

            // Cap to ~60 FPS (the software renderer does not vsync) to avoid spinning the CPU.
            double frameMs = (Stopwatch.GetTimestamp() - frameStart) * 1000.0 / Stopwatch.Frequency;
            if (frameMs < 16.0)
            {
                System.Threading.Thread.Sleep((int)(16.0 - frameMs));
            }
        }
    }

    private static unsafe IntPtr CreateWindow(Sdl sdl)
    {
        var window = (IntPtr)sdl.CreateWindow(
            "Harvest Rush", Sdl.WindowposUndefined, Sdl.WindowposUndefined,
            Layout.Width, Layout.Height, (uint)WindowFlags.AllowHighdpi);

        if (window == IntPtr.Zero)
        {
            Exception? error = sdl.GetErrorAsException();
            if (error != null)
            {
                throw error;
            }

            throw new Exception("Failed to create window.");
        }

        return window;
    }

    private static unsafe IntPtr CreateRenderer(Sdl sdl, IntPtr window)
    {
        // Software renderer: the accelerated Direct3D path crashes intermittently inside
        // RenderPresent on some Windows GPU drivers. This 2D game does not need the GPU.
        var renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Software);
        if (renderer == IntPtr.Zero)
        {
            Exception? error = sdl.GetErrorAsException();
            if (error != null)
            {
                throw error;
            }

            throw new Exception("Failed to create renderer.");
        }

        return renderer;
    }

    private static unsafe ReadOnlySpan<byte> GetKeyboardState(Sdl sdl)
    {
        return new ReadOnlySpan<byte>(sdl.GetKeyboardState(null), (int)KeyCode.Count);
    }

    private static unsafe void Destroy(Sdl sdl, IntPtr window, IntPtr renderer)
    {
        sdl.DestroyRenderer((Renderer*)renderer);
        sdl.DestroyWindow((Window*)window);
    }
}
