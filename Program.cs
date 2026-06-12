using System.Diagnostics;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var initResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (initResult < 0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Dino Dash",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                800, 800,
                (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
            );
            if (window == IntPtr.Zero)
                throw sdl.GetErrorAsException() ?? new Exception("Failed to create window.");
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            if (renderer == IntPtr.Zero)
                throw sdl.GetErrorAsException() ?? new Exception("Failed to create renderer.");
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }

        using var game = new Game(sdl, window, renderer);

        var timer = new Stopwatch();
        timer.Start();
        var ev = new Event();
        bool quit = false;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit) { quit = true; break; }
                game.ProcessEvent(ev);
            }

            float delta = Math.Min((float)timer.Elapsed.TotalSeconds, 0.05f);
            timer.Restart();

            game.Update(delta);
            game.Render();
        }

        unsafe { sdl.DestroyWindow((Window*)window); }
        sdl.Quit();
    }
}
