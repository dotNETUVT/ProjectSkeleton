using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());
        var init = sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer | Sdl.InitGamecontroller | Sdl.InitJoystick);
        if (init < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        const int width = 800;
        const int height = 800;

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Survival in Middle-earth",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                width,
                height,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);
        }

        if (window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            throw ex ?? new Exception("Failed to create window.");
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
            throw ex ?? new Exception("Failed to create renderer.");
        }

        ReadOnlySpan<byte> keys;
        unsafe
        {
            keys = new ReadOnlySpan<byte>(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var game = new Game(width, height);
        var ev = new Event();
        var timer = Stopwatch.StartNew();
        var quit = false;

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
                    var key = (KeyCode)ev.Key.Keysym.Scancode;
                    if (key == KeyCode.Escape)
                    {
                        quit = true;
                        break;
                    }

                    game.OnKeyDown(key);
                }

                if (ev.Type == (uint)EventType.Mousebuttondown)
                {
                    game.OnMouseDown((MouseButton)ev.Button.Button, ev.Button.X, ev.Button.Y);
                }
            }

            var dt = timer.Elapsed.TotalSeconds;
            timer.Restart();

            game.Update(dt, keys);
            unsafe
            {
                game.Render(sdl, (Renderer*)renderer);
            }
        }

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
