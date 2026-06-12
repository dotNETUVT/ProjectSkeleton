using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    //window de 768*768
    private const int WindowSize = 768;
    private const float RenderScale = 2.0f;

    public static unsafe void Main()
    {
        //sdlcontext incarca libSDL2 pentru arhitectura/OS 
        var sdl = new Sdl(new SdlContext());

        if (sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        var window = sdl.CreateWindow(
            "Mouse CSharpShooter",
            Sdl.WindowposCentered, Sdl.WindowposCentered,
            WindowSize, WindowSize,
            (uint)WindowFlags.AllowHighdpi);

        if (window == null)
        {
            throw sdl.GetErrorAsException() ?? new Exception("Failed to create window.");
        }

        // accelerated = folosire GPU (idee GenAI)
        var renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
        if (renderer == null)
        {
            throw sdl.GetErrorAsException() ?? new Exception("Failed to create renderer.");
        }

        //setari sugerate de GenAI
        sdl.RenderSetVSync(renderer, 1);

        sdl.RenderSetScale(renderer, RenderScale, RenderScale);

        ReadOnlySpan<byte> keyboard = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);

        using var game = new Game(sdl, renderer, window);

        var ev = new Event();
        var timer = Stopwatch.StartNew();
        var quit = false;

        //main loop
        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                switch ((EventType)ev.Type)
                {
                    case EventType.Quit:
                        quit = true;
                        break;

                    case EventType.Mousemotion:
                        game.OnMouseMotion(
                            (int)(ev.Motion.X / RenderScale),
                            (int)(ev.Motion.Y / RenderScale));
                        break;

                    case EventType.Mousebuttondown when ev.Button.Button == (byte)MouseButton.Primary:
                        game.OnLeftMouseButton(true);
                        break;

                    case EventType.Mousebuttonup when ev.Button.Button == (byte)MouseButton.Primary:
                        game.OnLeftMouseButton(false);
                        break;

                    case EventType.Keydown when (int)ev.Key.Keysym.Scancode == (int)KeyCode.Escape:
                        game.OnEscape();
                        break;

                    case EventType.Keydown when (int)ev.Key.Keysym.Scancode == (int)KeyCode.Space:
                        game.OnConfirm();
                        break;
                }
            }

            //secundele de la ultimul frame, se foloseste in matematica de viteza
            var dt = (float)timer.Elapsed.TotalSeconds;
            timer.Restart();

            game.Update(dt, keyboard);
            game.Render();
        }

        sdl.DestroyRenderer(renderer);
        sdl.DestroyWindow(window);
        sdl.Quit();
    }
}
