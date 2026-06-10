using System.Diagnostics;
using System.Drawing;
using Silk.NET.SDL;
using Silk.NET.Maths;

namespace SnakeGame;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 framesRenderedCounter = 0;
        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        Span<byte> mouseButtonStates = stackalloc byte[(int)MouseButton.Count];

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
                "SnakeGame", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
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
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
            //the logical 800x800 canvas needed to be scaled to the actual window to fix Retina/High-DPI
            sdl.RenderSetLogicalSize((Renderer*)renderer, Game.grid_size * Game.cell_pixels, Game.grid_size * Game.cell_pixels);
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

        Sprite head_sprite, body_sprite, burger_sprite, flames_sprite, corner_sprite; //loading sprites
        unsafe
        {
            var r = (Renderer*)renderer;
            string assets = Path.Combine(AppContext.BaseDirectory, "assets");
            head_sprite = new Sprite(sdl, r, Path.Combine(assets, "head.png"));
            body_sprite = new Sprite(sdl, r, Path.Combine(assets, "body.png"));
            burger_sprite = new Sprite(sdl, r, Path.Combine(assets, "burger.png"));
            flames_sprite = new Sprite(sdl, r, Path.Combine(assets, "flames.png"));
            corner_sprite = new Sprite(sdl, r, Path.Combine(assets, "corner_top_right.png"));

        }


        var startX = 100;
        var startY = 100;
        var endX = 200;
        var endY = 200;
        var game = new Game(); //construct the game
        var tick_interval = TimeSpan.FromMilliseconds(150); //made the snake advance every 150ms so speed stays the same
        var accumulated = TimeSpan.Zero;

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
                        if (keyboardState[(byte)KeyCode.LShift] > 0)
                        {
                            endX = ev.Motion.X;
                            endY = ev.Motion.Y;
                        }
                        else
                        {
                            startX = ev.Motion.X;
                            startY = ev.Motion.Y;
                        }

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
                        switch ((KeyCode)ev.Key.Keysym.Scancode)
                        {
                            case KeyCode.Up: game.change_direction(Direction.Up); break;
                            case KeyCode.W: game.change_direction(Direction.Up); break;
                            case KeyCode.Down: game.change_direction(Direction.Down); break;
                            case KeyCode.S: game.change_direction(Direction.Down); break;
                            case KeyCode.Left: game.change_direction(Direction.Left); break;
                            case KeyCode.A: game.change_direction(Direction.Left); break;
                            case KeyCode.Right: game.change_direction(Direction.Right); break;
                            case KeyCode.D: game.change_direction(Direction.Right); break;
                            case KeyCode.R: if (game.game_over) game = new Game(); break;
                        }
                        break;
                    }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();
            accumulated += elapsed; //advance the snake once 150ms, so speed is frame rate independent
            while (accumulated >= tick_interval)
            {
                game.update();
                accumulated -= tick_interval;
            }

            // game.render(renderer, RenderEvent{ elapsed, framesRenderedCounter++ });
            unsafe
            {
                var r = (Renderer *)renderer;

                int board = Game.grid_size * Game.cell_pixels;
                sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
                sdl.RenderClear(r);

                flames_sprite.Draw(r, new Rectangle<int>(0, 0, board, board));
                burger_sprite.Draw(r, new Rectangle<int>(game.Food.X * Game.cell_pixels, game.Food.Y * Game.cell_pixels, Game.cell_pixels, Game.cell_pixels));
                
                var snake = game.Snake.ToList();
                for (int i = 0; i < snake.Count; i++)
                {
                    var cell = snake[i];
                    var rect = new Rectangle<int>(cell.X * Game.cell_pixels, cell.Y * Game.cell_pixels, Game.cell_pixels, Game.cell_pixels);
                    if (i == 0)
                    {
                        //the head points from the neck toward the head so if length 1, use the live heading
                        Direction head_dir = snake.Count > 1 ? dir_between(snake[1], snake[0]) : game.current_direction;
                        head_sprite.Draw(r, rect, angle_for(head_dir));
                    }
                    else
                    {
                        Direction dir_to_head = dir_between(cell, snake[i - 1]);
                        bool is_corner = false;
                        Direction dir_to_tail = dir_to_head;
                        if (i < snake.Count - 1)
                        {
                            dir_to_tail = dir_between(cell, snake[i + 1]);
                            is_corner = is_horizontal(dir_to_head) != is_horizontal(dir_to_tail);
                        }
                        if (is_corner)
                            corner_sprite.Draw(r, rect, corner_angle(dir_to_head, dir_to_tail));
                        else
                            body_sprite.Draw(r, rect, is_horizontal(dir_to_head) ? 0 : 90);
                    }
                }

                string title = game.game_over
                    ? $"Snake  |  Score: {game.score}   Best: {game.high_score}   — game over (press R)"
                    : $"Snake  |  Score: {game.score}   Best: {game.high_score}";
                sdl.SetWindowTitle((Window*)window, title);


                sdl.RenderPresent(r);
            }

            ++framesRenderedCounter;
        }

        unsafe
        {
            head_sprite.Dispose();
            body_sprite.Dispose();
            burger_sprite.Dispose();
            flames_sprite.Dispose();
            corner_sprite.Dispose();
            sdl.DestroyWindow((Window*)window);
        }

        static Direction dir_between(Cell from, Cell to)
        {//compare two adjacent cells coordinates and name the direction between them
            if (to.X > from.X) return Direction.Right;
            else if (to.X < from.X) return Direction.Left;
            else if (to.Y > from.Y) return Direction.Down;
            else return Direction.Up;
        }

        static double angle_for(Direction d) => d switch
        {//rotation for the head sprite, art faces right so at (0°)
            Direction.Right => 0,
            Direction.Down => 90,
            Direction.Left => 180,
            Direction.Up => 270,
            _ => 0
        };

        static bool is_horizontal(Direction d) => d == Direction.Left || d == Direction.Right; //its true for left/right and false for up/down so we can tell the two axes apart
        static double corner_angle (Direction a, Direction b) //the initial corner_sprite is from top to right, the rest clockwise
        {
            if ((a == Direction.Up && b == Direction.Right) || (a == Direction.Right && b == Direction.Up)) return 0;
            else if ((a == Direction.Right && b == Direction.Down) || (a == Direction.Down && b == Direction.Right)) return 90;
            else if ((a == Direction.Down && b == Direction.Left) || (a == Direction.Left && b == Direction.Down)) return 180;
            else return 270; // the last part is for left and up
        }

        sdl.Quit();
    }
}
