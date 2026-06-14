using System;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public unsafe class AMAFGame
{
    private Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;
    private bool _quit = false;

    private Document _cerereTip;

    private bool _isDragging = false;
    private int _dragOffsetX = 0;
    private int _dragOffsetY = 0;

    public AMAFGame()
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
            "AMAF: Simulator", 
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
                switch ((EventType)ev.Type)
                {
                    case EventType.Quit:
                        _quit = true;
                        break;

                    case EventType.Mousebuttondown:
                        if (ev.Button.Button == 1)
                        {
                            int mouseX = ev.Button.X;
                            int mouseY = ev.Button.Y;

                            if (_cerereTip.ContainsPoint(mouseX, mouseY))
                            {
                                _isDragging = true;
                                _dragOffsetX = mouseX - _cerereTip.X;
                                _dragOffsetY = mouseY - _cerereTip.Y;
                            }
                        }
                        break;

                    case EventType.Mousebuttonup:
                        if (ev.Button.Button == 1)
                        {
                            _isDragging = false;
                        }
                        break;

                    case EventType.Mousemotion:
                        if (_isDragging)
                        {
                            _cerereTip.X = ev.Motion.X - _dragOffsetX;
                            _cerereTip.Y = ev.Motion.Y - _dragOffsetY;
                        }
                        break;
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
        
        var rect = new Rectangle<int>(_cerereTip.X, _cerereTip.Y, _cerereTip.Width, _cerereTip.Height);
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