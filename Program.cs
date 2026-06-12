using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static async Task Main()
    {
        using var sdlContext = new SdlContext();
        var sdl = new Sdl(sdlContext);

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        try
        {
            using var gameWindow = new GameWindow(sdl, "Dungeon Key Run", 1400, 1050);
            using var gameRenderer = new GameRenderer(sdl, gameWindow);
            var gameLogic = new GameLogic(gameRenderer, gameWindow);
            await gameLogic.InitializeAsync();

            var inputLogic = new InputLogic(sdl, gameLogic);
            var quit = false;
            while (!quit)
            {
                quit = inputLogic.ProcessInput();
                if (quit)
                {
                    break;
                }

                gameLogic.ProcessFrame();
                gameLogic.RenderFrame();
                System.Threading.Thread.Sleep(13);
            }
        }
        finally
        {
            sdl.Quit();
        }
    }
}
