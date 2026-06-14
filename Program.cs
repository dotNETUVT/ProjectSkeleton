using System;
using System.Diagnostics;
using System.IO;
using Silk.NET.SDL;
using Blackjack.Game;
using Blackjack.Rendering;

namespace Blackjack;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboardState;
        unsafe
        {
            keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
        }

        var ev = new Event();

        var sdlInitResult = sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        IntPtr window;
        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Blackjack", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 1000, 800,
                (uint)WindowFlags.Shown
            );

            if (window == IntPtr.Zero)
            {
                throw new Exception("Failed to create window.");
            }
        }

        IntPtr renderer;
        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)(RendererFlags.Accelerated | RendererFlags.Presentvsync));
        }

        if (renderer == IntPtr.Zero)
        {
            throw new Exception("Failed to create renderer.");
        }

        // Initialize dependencies
        var textureManager = new TextureManager(sdl, renderer);
        textureManager.LoadCards(Path.Combine("Assets", "cards"));

        var textRenderer = new TextRenderer(sdl, renderer, Path.Combine("Assets", "fonts", "Inter-Regular.ttf"));
        
        var game = new BlackjackGame();
        var tableRenderer = new TableRenderer(textureManager, textRenderer, game);

        bool quit = false;
        timer.Start();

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
                    case (uint)EventType.Mousemotion:
                    {
                        tableRenderer.HandleMouseMotion(ev.Motion.X, ev.Motion.Y);
                        break;
                    }
                    case (uint)EventType.Mousebuttondown:
                    {
                        if (ev.Button.Button == (byte)MouseButton.Primary)
                        {
                            tableRenderer.HandleMouseClick(ev.Button.X, ev.Button.Y);
                        }
                        break;
                    }
                }
            }

            double deltaTime = timer.Elapsed.TotalSeconds;
            timer.Restart();

            tableRenderer.Update(deltaTime);

            unsafe
            {
                var r = (Renderer*)renderer;
                tableRenderer.Render(renderer, sdl);
                sdl.RenderPresent(r);
            }
        }

        textureManager.Dispose();
        textRenderer.Dispose();

        unsafe
        {
            sdl.DestroyRenderer((Renderer*)renderer);
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}

