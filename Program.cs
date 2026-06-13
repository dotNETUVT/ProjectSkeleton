using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
            throw new SdlInitException("Failed to initialize SDL.");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Mines",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                GameRenderer.WindowWidth, GameRenderer.WindowHeight,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

            if (window == IntPtr.Zero)
                throw sdl.GetErrorAsException() ?? new Exception("Window creation failed.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        if (renderer == IntPtr.Zero)
            throw sdl.GetErrorAsException() ?? new Exception("Renderer creation failed.");

        var scores       = new ScoreManager();
        scores.LoadAsync().GetAwaiter().GetResult();

        var gameRenderer = new GameRenderer(sdl, renderer);
        var menuState    = new MenuState();
        var ev           = new Event();
        var timer        = new Stopwatch();

        AppScreen      screen = AppScreen.Menu;
        MinesweeperGame? game = null;

        // Enable text input for name entry
        sdl.StartTextInput();

        bool quit = false;
        timer.Start();

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                switch (ev.Type)
                {
                    case (uint)EventType.Quit:
                        quit = true;
                        break;

                    // ── Text input (for name) ────────────────────────────
                    case (uint)EventType.Textinput when screen == AppScreen.Menu:
                    {
                        unsafe
                        {
                            // ev.Text.Text is fixed byte[32]
                            string typed = GetTextInputString(ev);
                            if (menuState.PlayerName.Length < 16)
                                menuState.PlayerName += typed;
                        }
                        break;
                    }

                    // ── Key presses ──────────────────────────────────────
                    case (uint)EventType.Keydown:
                    {
                        int sym = ev.Key.Keysym.Sym;

                        if (screen == AppScreen.Menu)
                        {
                            if (sym == 8 && menuState.PlayerName.Length > 0)
                            {
                                // Backspace
                                menuState.PlayerName = menuState.PlayerName[..^1];
                            }
                            else if ((sym == 13 || sym == 271) && menuState.PlayerName.Trim().Length > 0)
                            {
                                // Enter — start game
                                StartGame(ref game, menuState, scores, sdl, ref screen);
                            }
                            else if (sym == 27)
                            {
                                quit = true;
                            }
                            // Tab cycles difficulty
                            else if (sym == 9)
                            {
                                menuState.SelectedDiff = (menuState.SelectedDiff + 1) % 4;
                            }
                        }
                        else if (screen == AppScreen.Playing && game is not null)
                        {
                            var sc = (KeyCode)ev.Key.Keysym.Scancode;
                            if (sc == KeyCode.Space && game.State == GameState.Playing && game.SafeRevealed > 0)
                            {
                                // Stop and save score
                                game.FinishEarly();
                                SaveAndPersist(scores, game);
                            }
                            else if (sc == KeyCode.R)
                            {
                                screen = AppScreen.Menu;
                                sdl.StartTextInput();
                            }
                            else if (sc == KeyCode.Escape)
                            {
                                quit = true;
                            }
                        }
                        break;
                    }

                    // ── Mouse clicks ─────────────────────────────────────
                    case (uint)EventType.Mousebuttondown:
                    {
                        int mx = ev.Button.X, my = ev.Button.Y;

                        if (screen == AppScreen.Menu)
                        {
                            // Check difficulty button clicks
                            var btns = GameRenderer.DiffButtons();
                            for (int i = 0; i < btns.Length; i++)
                            {
                                var b = btns[i];
                                if (mx >= b.Origin.X && mx < b.Origin.X + b.Size.X &&
                                    my >= b.Origin.Y && my < b.Origin.Y + b.Size.Y)
                                {
                                    menuState.SelectedDiff = i;
                                    break;
                                }
                            }

                            // Click on name input area
                            if (mx >= 14 && mx < GameRenderer.WindowWidth - 14 && my >= 108 && my < 148)
                                menuState.NameActive = true;
                        }
                        else if (screen == AppScreen.Playing && game is not null)
                        {
                            var btn = ev.Button.Button == 1 ? MouseButton.Primary : MouseButton.Secondary;
                            bool wasPlaying = game.State == GameState.Playing;
                            game.HandleClick(mx, my, btn);

                            // Save score when game ends naturally (all safe tiles revealed)
                            if (wasPlaying && game.State == GameState.Won)
                                SaveAndPersist(scores, game);
                        }
                        break;
                    }
                }
            }

            // Update game timer
            var elapsed = timer.Elapsed;
            timer.Restart();
            game?.Update(elapsed);

            // Render
            if (screen == AppScreen.Menu)
                gameRenderer.RenderMenu(menuState, scores);
            else if (game is not null)
                gameRenderer.RenderGame(game);
        }

        scores.SaveAsync().GetAwaiter().GetResult();

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }
        sdl.Quit();
    }

    private static void SaveAndPersist(ScoreManager scores, MinesweeperGame game)
    {
        scores.AddEntry(game.PlayerName, game.DifficultyName, game.Score);
        scores.SaveAsync().GetAwaiter().GetResult();
    }

    private static void StartGame(ref MinesweeperGame? game, MenuState menu,
        ScoreManager scores, Sdl sdl, ref AppScreen screen)
    {
        var config = MinesweeperGame.Difficulties[menu.SelectedDiff];
        game       = new MinesweeperGame(menu.PlayerName.Trim(), config);
        screen     = AppScreen.Playing;
        sdl.StopTextInput();
    }

    private static unsafe string GetTextInputString(Event ev)
    {
        byte* ptr = ev.Text.Text;
        int len = 0;
        while (len < 32 && ptr[len] != 0) len++;
        return System.Text.Encoding.UTF8.GetString(ptr, len);
    }
}
