using Silk.NET.SDL;

namespace TheAdventure;

public class GameWindow : IDisposable
{
    private readonly Sdl _sdl;
    private unsafe Window* _window;
    private bool _disposed;

    public GameWindow(Sdl sdl, string title, int width, int height)
    {
        _sdl = sdl;

        uint flags = (uint)WindowFlags.AllowHighdpi;
        int posX = Sdl.WindowposUndefined;
        int posY = Sdl.WindowposUndefined;

        unsafe
        {
            _window = sdl.CreateWindow(title, posX, posY, width, height, flags);
            if (_window == null)
            {
                throw new InvalidOperationException("Could not create the SDL window.");
            }
        }
    }

    public IntPtr CreateRenderer()
    {
        unsafe
        {
            uint flags = (uint)RendererFlags.Accelerated;
            Renderer* renderer = _sdl.CreateRenderer(_window, -1, flags);
            if (renderer == null)
            {
                throw new InvalidOperationException("Could not create the SDL renderer.");
            }
            _sdl.RenderSetVSync(renderer, 1);
            return (IntPtr)renderer;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        unsafe
        {
            _sdl.DestroyWindow(_window);
        }
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}