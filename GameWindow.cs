// AI-generated
using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class GameWindow : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Window* _window;
    private bool _disposed;

    public GameWindow(Sdl sdl, string title, int width, int height)
    {
        _sdl = sdl;
        _window = sdl.CreateWindow(
            title,
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            width,
            height,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi);

        if (_window == null)
        {
            var ex = sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create window.");
        }
    }

    public (int Width, int Height) Size
    {
        get
        {
            var width = 0;
            var height = 0;
            _sdl.GetWindowSize(_window, ref width, ref height);
            return (width, height);
        }
    }

    public Renderer* CreateRenderer()
    {
        var renderer = _sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
        if (renderer == null)
        {
            var ex = _sdl.GetErrorAsException();
            if (ex != null)
            {
                throw ex;
            }

            throw new InvalidOperationException("Failed to create renderer.");
        }

        _sdl.RenderSetVSync(renderer, 1);
        return renderer;
    }

    public void SetTitle(string title)
    {
        _sdl.SetWindowTitle(_window, title);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _sdl.DestroyWindow(_window);
        _disposed = true;
    }
}
// end AI-generated
