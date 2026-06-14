using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure.Game;
using TheAdventure.Rendering;

namespace TheAdventure;
// AI-generated
public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
        {
            throw sdl.GetErrorAsException() ?? (Exception)new InvalidOperationException("Failed to initialize SDL.");
        }

        nint window;
        unsafe
        {
            window = (nint)sdl.CreateWindow(
                "Tetris", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
                (uint)WindowFlags.Shown);

            if (window == 0)
            {
                throw sdl.GetErrorAsException() ?? (Exception)new InvalidOperationException("Failed to create window.");
            }
        }

        using var renderer = new GameRenderer(sdl, window);
        var game = new TetrisGame(new ScoreStore());
        var view = new GameView();

        var ev = new Event();
        var timer = Stopwatch.StartNew();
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
                        HandleKeyDown(game, (KeyCode)ev.Key.Keysym.Scancode, ev.Key.Repeat != 0, ref quit);
                        break;
                }
            }

            double deltaSeconds = Math.Min(timer.Elapsed.TotalSeconds, 0.1);
            timer.Restart();

            game.Update(deltaSeconds);
            view.Draw(renderer, game);
        }

        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }

    private static void HandleKeyDown(TetrisGame game, KeyCode key, bool repeat, ref bool quit)
    {
        switch (key)
        {
            case KeyCode.Escape:
                quit = true;
                break;
            case KeyCode.Left:
                game.Stanga();
                break;
            case KeyCode.Right:
                game.MoveRight();
                break;
            case KeyCode.Down:
                game.PuneJosUsr();
                break;
            case KeyCode.Up when !repeat:
            case KeyCode.X when !repeat:
                game.Roteste();
                break;
            case KeyCode.Space when !repeat:
                game.PuneJosRpd();
                break;
            case KeyCode.P when !repeat:
                game.Pauza();
                break;
            case KeyCode.R when !repeat:
                game.Reset();
                break;
        }
    }
}
// end AI-generated
