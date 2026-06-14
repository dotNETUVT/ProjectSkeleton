using Silk.NET.SDL;
using System.Diagnostics;


namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 framesRenderedCounter = 0;
        var timer = new Stopwatch();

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
                "Astronaut Survivor | ENTER = Start | WASD = Move | Collect Oxygen | Reach the Ship!", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );

            if (window == IntPtr.Zero)
            {
                var ex = sdl.GetErrorAsException();
                if (ex != null) throw ex;
                throw new Exception("Failed to create window.");
            }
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
            if (ex != null) throw ex;
            throw new Exception("Failed to create renderer.");
        }

        var game = new GameEngine();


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
                    case (uint)EventType.Keydown:
                        {
                            if (ev.Key.Keysym.Scancode == (Scancode)KeyCode.Escape)
                                quit = true;
                            if (ev.Key.Keysym.Scancode == (Scancode)KeyCode.Return)
                                game.PressEnter();
                            break;
                        }
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();

            // citim tastatura in fiecare frame
            ReadOnlySpan<byte> keyboardState;
            unsafe
            {
                keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
            }

            game.Update(
                  keyboardState[(byte)KeyCode.W] > 0,
                  keyboardState[(byte)KeyCode.S] > 0,
                  keyboardState[(byte)KeyCode.A] > 0,
                  keyboardState[(byte)KeyCode.D] > 0,
                  elapsed.TotalSeconds
              );

            unsafe
            {
                var r = (Renderer*)renderer;

                if (game.State == GameState.Start)
                    sdl.SetWindowTitle((Window*)window, "Astronaut Survivor | Press ENTER to Start!");
                else if (game.State == GameState.GameOver)
                    sdl.SetWindowTitle((Window*)window, "GAME OVER! Press ENTER to Restart!");
                else if (game.State == GameState.Win)
                    sdl.SetWindowTitle((Window*)window, "YOU WIN! Press ENTER to Play Again!");
                else
                    sdl.SetWindowTitle((Window*)window, $"Oxygen: {game.OxygenCollected}/15 | Best: {game.HighScore} | Lives: {game.PlayerHP} | Reach the GREEN SHIP!");

                sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
                sdl.RenderClear(r);
                game.Render(sdl, r);
                sdl.RenderPresent(r);
            }
            ++framesRenderedCounter;
        }

        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}