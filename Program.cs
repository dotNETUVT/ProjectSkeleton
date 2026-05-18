using Silk.NET.SDL;
using TheAdventure.Persistence;

namespace TheAdventure;

public class Program
{
    private const int WindowWidth = 800;
    private const int WindowHeight = 800;
    private const string HighScoreFileName = "highscore.json";

    public static async Task Main()
    {
        SdlContext sdlContext = new SdlContext();
        Sdl sdl = new Sdl(sdlContext);

        uint initFlags = Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer;
        int initResult = sdl.Init(initFlags);
        if (initResult < 0)
        {
            throw new InvalidOperationException("SDL failed to initialize.");
        }

        string baseDirectory = AppContext.BaseDirectory;
        string highScorePath = Path.Combine(baseDirectory, HighScoreFileName);
        HighScoreStore highScoreStore = new HighScoreStore(highScorePath);

        int initialHighScore = 0;
        try
        {
            initialHighScore = await highScoreStore.LoadAsync();
        }
        catch (SaveDataException error)
        {
            Console.WriteLine("Could not load saved high score: " + error.Message);
        }

        int finalHighScore = initialHighScore;

        try
        {
            GameWindow window = new GameWindow(sdl, "Snake", WindowWidth, WindowHeight);
            GameRenderer renderer = new GameRenderer(sdl, window);
            InputLogic input = new InputLogic(sdl);
            GameLogic game = new GameLogic(renderer, WindowWidth, WindowHeight);

            game.SetInitialHighScore(initialHighScore);

            try
            {
                DateTimeOffset previousFrameTime = DateTimeOffset.UtcNow;

                while (true)
                {
                    DateTimeOffset currentFrameTime = DateTimeOffset.UtcNow;
                    double deltaMs = (currentFrameTime - previousFrameTime).TotalMilliseconds;
                    previousFrameTime = currentFrameTime;

                    input.ProcessInput();
                    if (input.QuitRequested)
                    {
                        break;
                    }

                    game.Update(deltaMs, input.RequestedDirection, input.RestartRequested);
                    game.Render();

                    System.Threading.Thread.Sleep(13);
                }

                finalHighScore = game.HighScore;
            }
            finally
            {
                renderer.Dispose();
                window.Dispose();
            }
        }
        finally
        {
            if (finalHighScore > initialHighScore)
            {
                try
                {
                    await highScoreStore.SaveAsync(finalHighScore);
                }
                catch (SaveDataException error)
                {
                    Console.WriteLine("Could not save high score: " + error.Message);
                }
            }

            sdl.Quit();
            sdlContext.Dispose();
        }
    }
}