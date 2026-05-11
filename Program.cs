using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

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
                "X-GEN", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi | (uint)WindowFlags.FullscreenDesktop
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

        int windowWidth = 800, windowHeight = 800;
        unsafe
        {
            int w, h;
            sdl.GetWindowSize((Window*)window, &w, &h);
            windowWidth = w;
            windowHeight = h;
        }

        var gameLogic = new GameLogic();
        var inputLogic = new InputLogic();
        var gameRenderer = new GameRenderer(sdl, renderer, windowWidth, windowHeight);
        var menuSystem = new MenuSystem();

        gameLogic.InitializeGame(gameRenderer, windowWidth, windowHeight);
        menuSystem.LoadTextures(gameRenderer);

        gameLogic.OnExitToMenu += () => {
            var field = typeof(MenuSystem).GetField("_currentState", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
                field.SetValue(menuSystem, GameState.MainMenu);
        };

        int mouseX = 0, mouseY = 0;

        bool quit = false;
        while (!quit)
        {
            unsafe
            {
                int w, h;
                sdl.GetWindowSize((Window*)window, &w, &h);
                if (w != windowWidth || h != windowHeight)
                {
                    windowWidth = w;
                    windowHeight = h;
                    gameRenderer.UpdateWindowSize(windowWidth, windowHeight);
                    gameLogic.SetWindowSize(windowWidth, windowHeight);
                }
            }

            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                switch (ev.Type)
                {
                    case (uint)EventType.Mousemotion:
                        mouseX = ev.Motion.X;
                        mouseY = ev.Motion.Y;
                        break;
                    case (uint)EventType.Mousebuttondown:
                        if (ev.Button.Button < mouseButtonStates.Length)
                            mouseButtonStates[ev.Button.Button] = 1;
                        break;
                    case (uint)EventType.Mousebuttonup:
                        if (ev.Button.Button < mouseButtonStates.Length)
                            mouseButtonStates[ev.Button.Button] = 0;
                        break;
                    case (uint)EventType.Windowevent:
                        if (ev.Window.Event == (byte)WindowEventID.SizeChanged)
                        {
                            unsafe
                            {
                                int w, h;
                                sdl.GetWindowSize((Window*)window, &w, &h);
                                windowWidth = w;
                                windowHeight = h;
                                gameRenderer.UpdateWindowSize(windowWidth, windowHeight);
                                gameLogic.SetWindowSize(windowWidth, windowHeight);
                            }
                        }
                        break;
                }
            }

            var elapsed = timer.Elapsed;
            timer.Restart();
            float deltaTime = (float)elapsed.TotalSeconds;
            if (deltaTime > 0.033f) deltaTime = 0.033f;

            inputLogic.Update(keyboardState, mouseButtonStates, mouseX, mouseY,
                keyboardState[(int)KeyCode.Escape] == 1);

            if (inputLogic.QuitRequested)
            {
                quit = true;
                break;
            }

            menuSystem.Update(deltaTime, inputLogic);
            if (menuSystem.ShouldExit())
            {
                quit = true;
                break;
            }

            unsafe
            {
                var r = (Renderer*)renderer;

                if (menuSystem.CurrentState == GameState.Playing)
                {
                    gameLogic.ProcessFrame(deltaTime, inputLogic);
                    gameRenderer.Render(gameLogic, r);
                }
                else
                {
                    gameRenderer.RenderMenu(menuSystem, gameLogic, inputLogic, windowWidth, windowHeight);
                }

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