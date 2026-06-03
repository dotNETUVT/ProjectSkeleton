using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure.Game;
using TheAdventure.Game.Exceptions;
using TheAdventure.Game.Rendering;

namespace TheAdventure;

public static class Program
{
    // Must be a synchronous Main so SDL runs on the macOS main thread.
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
            throw new GameException($"Failed to initialize SDL: {sdl.GetErrorS()}");

        var scores = new ScoreRepository(GameConfig.HighScoreFile);
        // Load high score synchronously — file is tiny, blocking is fine here.
        scores.LoadAsync().GetAwaiter().GetResult();

        RunGame(sdl, scores);

        sdl.Quit();
    }

    private static unsafe void RunGame(Sdl sdl, ScoreRepository scores)
    {
        var window = sdl.CreateWindow(
            "Paws And Peril",
            Sdl.WindowposUndefined, Sdl.WindowposUndefined,
            GameConfig.ScreenWidth, GameConfig.ScreenHeight,
            (uint)WindowFlags.Shown);

        if (window == null)
            throw new GameException($"Failed to create window: {sdl.GetErrorS()}");

        var sdlRenderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
        if (sdlRenderer == null)
            throw new GameException($"Failed to create renderer: {sdl.GetErrorS()}");

        sdl.RenderSetVSync(sdlRenderer, 1);

        var renderer = new SdlRenderer(sdl, sdlRenderer);

        using var game = new PawsAndPerilGame(renderer, scores);

        string assetsDir = Path.Combine(
            Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!,
            "Assets");
        game.LoadAssets(assetsDir);

        var timer = new Stopwatch();
        var ev    = new Event();
        bool quit = false;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                switch ((EventType)ev.Type)
                {
                    case EventType.Quit:
                        quit = true;
                        break;
                    case EventType.Keydown:
                        game.HandleKeyDown((KeyCode)ev.Key.Keysym.Scancode);
                        break;
                    case EventType.Keyup:
                        game.HandleKeyUp((KeyCode)ev.Key.Keysym.Scancode);
                        break;
                }
            }

            float delta = (float)timer.Elapsed.TotalSeconds;
            timer.Restart();

            try
            {
                game.Update(delta);
            }
            catch (GameException ex) when (ex.Message.Contains("quit"))
            {
                quit = true;
                continue;
            }

            game.Draw();
        }

        sdl.DestroyRenderer(sdlRenderer);
        sdl.DestroyWindow(window);
    }
}
