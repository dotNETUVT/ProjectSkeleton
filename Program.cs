using Silk.NET.SDL;
using TheAdventure.Game;
using TheAdventure.Rendering;
using TheAdventure.World;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var sdlInitResult = sdl.Init(
            Sdl.InitVideo |
            Sdl.InitAudio |
            Sdl.InitEvents |
            Sdl.InitTimer |
            Sdl.InitGamecontroller |
            Sdl.InitJoystick);

        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;

        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Treasure Escape",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                800,
                800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

            if (window == IntPtr.Zero)
            {
                var exception = sdl.GetErrorAsException();

                if (exception is not null)
                {
                    throw exception;
                }

                throw new InvalidOperationException("Failed to create window.");
            }
        }

        IntPtr renderer;

        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer(
                (Window*)window,
                -1,
                (uint)RendererFlags.Accelerated);

            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == IntPtr.Zero)
        {
            var exception = sdl.GetErrorAsException();

            if (exception is not null)
            {
                throw exception;
            }

            throw new InvalidOperationException("Failed to create renderer.");
        }

        var game = GameState.CreateDefault();
        var gameRenderer = new SdlGameRenderer();
        var ev = new Event();
        var quit = false;
        var pendingDirection = Direction.None;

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
                    var keyCode = (KeyCode)ev.Key.Keysym.Scancode;

                    if (keyCode == KeyCode.Escape)
                    {
                        quit = true;
                        break;
                    }

                    if (keyCode == KeyCode.R)
                    {
                        game = GameState.CreateDefault();
                        pendingDirection = Direction.None;
                        continue;
                    }

                    pendingDirection = GetDirectionFromKey(keyCode);
                }
            }

            if (pendingDirection != Direction.None)
            {
                game.Update(pendingDirection);
                pendingDirection = Direction.None;
            }

            unsafe
            {
                sdl.SetWindowTitle((Window*)window, BuildWindowTitle(game));
                gameRenderer.Render(sdl, (Renderer*)renderer, game);
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }

    private static Direction GetDirectionFromKey(KeyCode keyCode)
    {
        return keyCode switch
        {
            KeyCode.W or KeyCode.Up => Direction.Up,
            KeyCode.S or KeyCode.Down => Direction.Down,
            KeyCode.A or KeyCode.Left => Direction.Left,
            KeyCode.D or KeyCode.Right => Direction.Right,
            _ => Direction.None
        };
    }

    private static string BuildWindowTitle(GameState game)
    {
        var statusText = game.Status switch
        {
            GameStatus.Running => "Running",
            GameStatus.Won => "You won! Press R to restart",
            GameStatus.Lost => "Game over! Press R to restart",
            _ => "Unknown"
        };

        return $"Treasure Escape | Score: {game.Player.Score} | Treasures: {game.CollectedTreasures}/{game.RequiredTreasures} | {statusText}";
    }
}