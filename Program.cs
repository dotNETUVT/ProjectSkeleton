using System.Diagnostics;
using Silk.NET.SDL;
using SdlRect = Silk.NET.Maths.Rectangle<int>;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 framesRenderedCounter = 0;
        var timer = new Stopwatch();


        byte[] mouseButtonStates = new byte[(int)MouseButton.Count];
        int mouseX = 0;
        int mouseY = 0;


        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "The Adventure", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex != null)
                {
                    throw ex;
                }

                throw new Exception("Failed to create window.");
            }

            sdl.RaiseWindow((Window*)window);
            sdl.SetWindowInputFocus((Window*)window);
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

            throw new Exception("Failed to create renderer.");
        }
        using var highscoreRepo = new FileHighScoreRepository("highscore.json");
        int highScore = highscoreRepo.LoadHighScoreAsync().GetAwaiter().GetResult();
        bool highScoreSaved = false;

        var snakeGame = new SnakeGame();
        double timeAccumulator = 0.0;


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

                switch (ev.Type)
                {
                    case (uint)EventType.Windowevent:
                    {
                        switch (ev.Window.Event)
                        {
                            case (byte)WindowEventID.Shown:
                            case (byte)WindowEventID.Exposed:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Hidden:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Moved:
                            {
                                break;
                            }
                            case (byte)WindowEventID.SizeChanged:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Minimized:
                            case (byte)WindowEventID.Maximized:
                            case (byte)WindowEventID.Restored:
                                break;
                            case (byte)WindowEventID.Enter:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Leave:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusGained:
                            {
                                break;
                            }
                            case (byte)WindowEventID.FocusLost:
                            {
                                break;
                            }
                            case (byte)WindowEventID.Close:
                            {
                                break;
                            }
                            case (byte)WindowEventID.TakeFocus:
                            {
                                unsafe
                                {
                                    sdl.SetWindowInputFocus(sdl.GetWindowFromID(ev.Window.WindowID));
                                }

                                break;
                            }
                        }

                        break;
                    }

                    case (uint)EventType.Fingermotion:
                    {
                        break;
                    }

                    case (uint)EventType.Mousemotion:
                    {
                        mouseX = ev.Motion.X;
                        mouseY = ev.Motion.Y;
                        break;
                    }

                    case (uint)EventType.Fingerdown:
                    {
                        mouseButtonStates[(byte)MouseButton.Primary] = 1;
                        break;
                    }
                    case (uint)EventType.Mousebuttondown:
                    {
                        mouseButtonStates[ev.Button.Button] = 1;
                        break;
                    }

                    case (uint)EventType.Fingerup:
                    {
                        mouseButtonStates[(byte)MouseButton.Primary] = 0;
                        break;
                    }

                    case (uint)EventType.Mousebuttonup:
                    {
                        mouseButtonStates[ev.Button.Button] = 0;
                        if (snakeGame.IsGameOver && ev.Button.Button == (byte)MouseButton.Primary)
                        {
                            if (mouseX >= 300 && mouseX < 500 && mouseY >= 375 && mouseY < 423)
                            {
                                snakeGame.Reset();
                                highScoreSaved = false;
                            }
                            else if (mouseX >= 300 && mouseX < 500 && mouseY >= 445 && mouseY < 493)
                            {
                                quit = true;
                            }
                        }
                        break;
                    }

                    case (uint)EventType.Mousewheel:
                    {
                        break;
                    }

                    case (uint)EventType.Keyup:
                    {
                        break;
                    }

                    case (uint)EventType.Keydown:
                    {
                        var key = (KeyCode)ev.Key.Keysym.Scancode;
                        if (snakeGame.IsGameOver && (key == KeyCode.Space || key == KeyCode.Return))
                        {
                            snakeGame.Reset();
                            highScoreSaved = false;
                            Console.WriteLine("Game Restarted!");
                            break;
                        }

                        if (snakeGame.IsGameOver && key == KeyCode.Escape)
                        {
                            quit = true;
                            break;
                        }

                        var newDirection = key switch
                        {
                            KeyCode.W or KeyCode.Up => Direction.Up,
                            KeyCode.S or KeyCode.Down => Direction.Down,
                            KeyCode.A or KeyCode.Left => Direction.Left,
                            KeyCode.D or KeyCode.Right => Direction.Right,
                            _ => (Direction?)null
                        };

                        if (newDirection.HasValue)
                        {
                            var isOpposite = (newDirection.Value, snakeGame.CurrentDirection) switch
                            {
                                (Direction.Up, Direction.Down) => true,
                                (Direction.Down, Direction.Up) => true,
                                (Direction.Left, Direction.Right) => true,
                                (Direction.Right, Direction.Left) => true,
                                _ => false
                            };

                            if (!isOpposite)
                            {
                                snakeGame.CurrentDirection = newDirection.Value;
                            }
                        }                        break;
                    }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();

            timeAccumulator += elapsed.TotalSeconds;
            if (timeAccumulator > 0.3) timeAccumulator = 0.3;
            if (timeAccumulator >= 0.15)
            {
                timeAccumulator -= 0.15;
                if (!snakeGame.IsGameOver)
                {
                    snakeGame.Update();
                }
                else if (!highScoreSaved)
                {
                    highScoreSaved = true;
                    if (snakeGame.Score > highScore)
                    {
                        highScore = snakeGame.Score;
                        highscoreRepo.SaveHighScoreAsync(highScore).GetAwaiter().GetResult();
                        Console.WriteLine($"New High Score Saved: {highScore}!");
                    }
                    else
                    {
                        Console.WriteLine($"Game Over! Your Score: {snakeGame.Score}. High Score: {highScore}");
                    }
                }
            }

            // AI-generated
            unsafe
            {
                var r = (Renderer *)renderer;

                sdl.SetRenderDrawColor(r, 33, 33, 33, 255);
                sdl.RenderClear(r);

                // Render snake elements as green rects
                sdl.SetRenderDrawColor(r, 0, 255, 0, 255);
                foreach (var segment in snakeGame.Body)
                {
                    var segmentRect = new SdlRect(
                        segment.X * Constants.TileSize,
                        segment.Y * Constants.TileSize,
                        Constants.TileSize,
                        Constants.TileSize
                    );
                    sdl.RenderFillRect(r, ref segmentRect);
                }

                // Render food as a red rect
                sdl.SetRenderDrawColor(r, 255, 0, 0, 255);
                var foodRect = new SdlRect(
                    snakeGame.Food.X * Constants.TileSize,
                    snakeGame.Food.Y * Constants.TileSize,
                    Constants.TileSize,
                    Constants.TileSize
                );
                sdl.RenderFillRect(r, ref foodRect);
                // HUD: score and high score shown during play
                if (!snakeGame.IsGameOver)
                {
                    const int hudScale = 2;
                    string hudScore = "SCORE: " + snakeGame.Score;
                    string hudBest = "BEST: " + highScore;
                    sdl.SetRenderDrawColor(r, 200, 200, 200, 255);
                    PixelFont.DrawText(sdl, r, hudScore, 8, 8, hudScale);
                    sdl.SetRenderDrawColor(r, 255, 220, 0, 255);
                    PixelFont.DrawText(sdl, r, hudBest, 8, 8 + 7 * hudScale + 4, hudScale);
                }

                if (snakeGame.IsGameOver)
                {
                    // Semi-transparent dark overlay
                    sdl.SetRenderDrawBlendMode(r, BlendMode.Blend);
                    sdl.SetRenderDrawColor(r, 0, 0, 0, 180);
                    var overlay = new SdlRect(0, 0, Constants.WindowWidth, Constants.WindowHeight);
                    sdl.RenderFillRect(r, ref overlay);
                    sdl.SetRenderDrawBlendMode(r, BlendMode.None);

                    // "GAME OVER" — white, scale 4
                    const int gameOverScale = 4;
                    var gameOverText = "GAME OVER";
                    int gameOverX = (Constants.WindowWidth - PixelFont.MeasureText(gameOverText, gameOverScale)) / 2;
                    sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                    PixelFont.DrawText(sdl, r, gameOverText, gameOverX, 260, gameOverScale);

                    // Score — yellow, scale 3
                    const int scoreScale = 3;
                    string scoreText = "SCORE: " + snakeGame.Score;
                    int scoreX = (Constants.WindowWidth - PixelFont.MeasureText(scoreText, scoreScale)) / 2;
                    sdl.SetRenderDrawColor(r, 255, 220, 0, 255);
                    PixelFont.DrawText(sdl, r, scoreText, scoreX, 310, scoreScale);

                    // High score — cyan, scale 2
                    const int hsScale = 2;
                    string hsText = "BEST: " + highScore;
                    int hsX = (Constants.WindowWidth - PixelFont.MeasureText(hsText, hsScale)) / 2;
                    sdl.SetRenderDrawColor(r, 0, 220, 220, 255);
                    PixelFont.DrawText(sdl, r, hsText, hsX, 345, hsScale);

                    // Buttons: x=300, w=200, h=48
                    const int btnX = 300, btnW = 200, btnH = 48;
                    const int tryY = 375, closeY = 445;
                    const int btnScale = 2, btnTxtH = 7 * btnScale;

                    // TRY AGAIN
                    bool onTry = mouseX >= btnX && mouseX < btnX + btnW && mouseY >= tryY && mouseY < tryY + btnH;
                    var tryRect = new SdlRect(btnX, tryY, btnW, btnH);
                    sdl.SetRenderDrawColor(r, 40, onTry ? (byte)160 : (byte)100, 40, 255);
                    sdl.RenderFillRect(r, ref tryRect);
                    sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                    int tryTxtW = PixelFont.MeasureText("TRY AGAIN", btnScale);
                    PixelFont.DrawText(sdl, r, "TRY AGAIN", btnX + (btnW - tryTxtW) / 2, tryY + (btnH - btnTxtH) / 2, btnScale);

                    // CLOSE
                    bool onClose = mouseX >= btnX && mouseX < btnX + btnW && mouseY >= closeY && mouseY < closeY + btnH;
                    var closeRect = new SdlRect(btnX, closeY, btnW, btnH);
                    sdl.SetRenderDrawColor(r, onClose ? (byte)160 : (byte)100, 40, 40, 255);
                    sdl.RenderFillRect(r, ref closeRect);
                    sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
                    int closeTxtW = PixelFont.MeasureText("CLOSE", btnScale);
                    PixelFont.DrawText(sdl, r, "CLOSE", btnX + (btnW - closeTxtW) / 2, closeY + (btnH - btnTxtH) / 2, btnScale);
                }


                sdl.RenderPresent(r);
            }
            // end AI-generated

            ++framesRenderedCounter;
        }

        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
