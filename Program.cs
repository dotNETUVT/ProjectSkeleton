using System.Diagnostics;
using Silk.NET.SDL;
using DungeonSnake.Game;
using DungeonSnake.Rendering;

namespace DungeonSnake;

public static class Program
{
    private static readonly TimeSpan TickRate = TimeSpan.FromSeconds(1d / 8d);

    public static async Task Main()
    {
        using var sdlContext = new SdlContext();
        var sdl = new Sdl(sdlContext);
        var highScoreStore = new HighScoreStore("DungeonSnake");
        var game = new SnakeGame(20, 20)
        {
            HighScore = await highScoreStore.LoadAsync(),
        };

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw SdlFailure(sdl, "Failed to initialize SDL.");
        }

        RunApplication(sdl, game, highScoreStore);
    }

    private static unsafe void RunApplication(Sdl sdl, SnakeGame game, IHighScoreStore highScoreStore)
    {
        Window* window = null;
        Renderer* renderer = null;

        try
        {
            window = CreateWindow(sdl);
            renderer = CreateRenderer(sdl, window);
            using var gameRenderer = new GameRenderer(sdl, renderer);

            RunGameLoop(sdl, window, gameRenderer, game, highScoreStore);
        }
        finally
        {
            if (renderer != null)
            {
                sdl.DestroyRenderer(renderer);
            }

            if (window != null)
            {
                sdl.DestroyWindow(window);
            }

            sdl.Quit();
        }
    }

    private static unsafe Window* CreateWindow(Sdl sdl)
    {
        var window = sdl.CreateWindow(
            "Dungeon Snake",
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            GameRenderer.WindowSize,
            GameRenderer.WindowSize,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

        if (window == null)
        {
            throw SdlFailure(sdl, "Failed to create window.");
        }

        return window;
    }

    private static unsafe Renderer* CreateRenderer(Sdl sdl, Window* window)
    {
        var renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
        if (renderer == null)
        {
            throw SdlFailure(sdl, "Failed to create renderer.");
        }

        sdl.RenderSetVSync(renderer, 1);
        return renderer;
    }

    private static unsafe void RunGameLoop(
        Sdl sdl,
        Window* window,
        GameRenderer renderer,
        SnakeGame game,
        IHighScoreStore highScoreStore)
    {
        var ev = new Event();
        var clock = Stopwatch.StartNew();
        var lastFrame = clock.Elapsed;
        var tickAccumulator = TimeSpan.Zero;
        var quit = false;

        UpdateWindowTitle(sdl, window, game);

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
                    // Convert SDL key codes into game actions in one place.
                    var command = ReadCommand((KeyCode)ev.Key.Keysym.Scancode);
                    quit = HandleCommand(command, game) || quit;
                }
            }

            var now = clock.Elapsed;
            tickAccumulator += now - lastFrame;
            lastFrame = now;

            // Move the snake on a fixed timer so speed does not depend on FPS.
            while (tickAccumulator >= TickRate)
            {
                var previousStatus = game.Status;

                game.Tick();

                if (previousStatus is GameStatus.Playing && game.Status is GameStatus.Won or GameStatus.Lost)
                {
                    // Only write the score after a finished round.
                    SaveHighScore(highScoreStore, game.HighScore);
                }

                tickAccumulator -= TickRate;
            }

            UpdateWindowTitle(sdl, window, game);
            renderer.Render(game);
            sdl.Delay(1);
        }
    }

    private static bool HandleCommand(PlayerCommand command, SnakeGame game)
    {
        switch (command)
        {
            case PlayerCommand.Quit:
                return true;
            case PlayerCommand.Start:
                game.Start();
                return false;
            case PlayerCommand.Up:
                game.ChangeDirection(Direction.Up);
                return false;
            case PlayerCommand.Down:
                game.ChangeDirection(Direction.Down);
                return false;
            case PlayerCommand.Left:
                game.ChangeDirection(Direction.Left);
                return false;
            case PlayerCommand.Right:
                game.ChangeDirection(Direction.Right);
                return false;
            case PlayerCommand.None:
            default:
                return false;
        }
    }

    private static PlayerCommand ReadCommand(KeyCode keyCode)
    {
        return keyCode switch
        {
            KeyCode.Escape => PlayerCommand.Quit,
            KeyCode.Space or KeyCode.Return => PlayerCommand.Start,
            KeyCode.Up or KeyCode.W => PlayerCommand.Up,
            KeyCode.Down or KeyCode.S => PlayerCommand.Down,
            KeyCode.Left or KeyCode.A => PlayerCommand.Left,
            KeyCode.Right or KeyCode.D => PlayerCommand.Right,
            _ => PlayerCommand.None,
        };
    }

    private static unsafe void UpdateWindowTitle(Sdl sdl, Window* window, SnakeGame game)
    {
        var action = game.Status switch
        {
            GameStatus.Ready => "Press Space to start",
            GameStatus.Playing => "WASD or arrows to move",
            GameStatus.Won => "You won - press Space to restart",
            GameStatus.Lost => "Game over - press Space to restart",
            _ => string.Empty,
        };

        sdl.SetWindowTitle(window, $"Dungeon Snake | Score {game.Score} | High {game.HighScore} | {action}");
    }

    private static void SaveHighScore(IHighScoreStore highScoreStore, int highScore)
    {
        highScoreStore.SaveAsync(highScore).GetAwaiter().GetResult();
    }

    private static Exception SdlFailure(Sdl sdl, string fallbackMessage)
    {
        return (Exception?)sdl.GetErrorAsException() ?? new InvalidOperationException(fallbackMessage);
    }

    private enum PlayerCommand
    {
        None,
        Start,
        Quit,
        Up,
        Down,
        Left,
        Right,
    }
}
