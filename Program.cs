using System.Diagnostics;
using Silk.NET.SDL;
using Snake.Game;
using Snake.Input;
using Snake.Rendering;

namespace Snake;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new Snake.Rendering.SdlContext());

        UInt64 framesRenderedCounter = 0;
        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)Snake.Input.KeyCode.Count);
        }

        Span<byte> mouseButtonStates = stackalloc byte[(int)MouseButton.Count];

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller |
                                     Sdl.InitJoystick);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        BoardRenderer mr = new BoardRenderer(sdl);

        GameLogic game = new GameLogic(10, 10);
        GameState state = game.state;
        int hs = PersistentState.LoadHighScore();

        while (!state.IsDead)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    state.IsDead = true;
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
                            Console.WriteLine($"Key down: {(Snake.Input.KeyCode)ev.Key.Keysym.Scancode}");
                            // get action
                            UserAction action = Handler.KeyToAction((Snake.Input.KeyCode)ev.Key.Keysym.Scancode);
                            // act
                            game.Act(action);
                            break;
                        }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();

            game.Step(elapsed.TotalSeconds);
            // save new hs if needed
            if(state.Score > hs)
            {
                hs = state.Score;
                PersistentState.SaveHighScore(hs);
            }
            mr.Render(state, hs);

            ++framesRenderedCounter;
        }

        mr.Quit();

        sdl.Quit();
    }
}
