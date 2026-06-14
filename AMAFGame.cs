using System;
using Silk.NET.SDL;

namespace TheAdventure;

public unsafe class AmafGame
{
    private Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;
    private bool _quit = false;

    private Document _cerereTip;

    public AmafGame()
    {
        _sdl = new Sdl(new SdlContext());
        _cerereTip = new Document(300, 250, 200, 300, 255, 255, 255);
    }

    public void Run()
    {
        InitializeSdl();
        GameLoop();
        Cleanup();
    }

    private void InitializeSdl()
    {
        if (_sdl.Init(Sdl.InitVideo | Sdl.InitEvents) < 0)
            throw new InvalidOperationException("Failed to initialize SDL.");

        _window = (Window*)_sdl.CreateWindow(
            "AMAF: Simulator de Birocratie",
            Sdl.WindowposUndefined, Sdl.WindowposUndefined,
            800, 800,
            (uint)WindowFlags.Shown
        );

        if (_window == null) throw new Exception("Failed to create window.");

        _renderer = (Renderer*)_sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
        if (_renderer == null) throw new Exception("Failed to create renderer.");
    }

    private void GameLoop()
    {
        var ev = new Event();

        while (!_quit)
        {
            while (_sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    _quit = true;
                }
            }

            Render();
        }
    }

    private void Render()
    {
        _sdl.SetRenderDrawColor(_renderer, 100, 100, 100, 255);
        _sdl.RenderClear(_renderer);

        _sdl.SetRenderDrawColor(_renderer, _cerereTip.R, _cerereTip.G, _cerereTip.B, 255);
        
        var rect = new Rect
        {
            X = _cerereTip.X,
            Y = _cerereTip.Y,
            W = _cerereTip.Width,
            H = _cerereTip.Height
        };
        
        _sdl.RenderFillRect(_renderer, ref rect);

        _sdl.RenderPresent(_renderer);
    }

    private void Cleanup()
    {
        _sdl.DestroyRenderer(_renderer);
        _sdl.DestroyWindow(_window);
        _sdl.Quit();
    }
}