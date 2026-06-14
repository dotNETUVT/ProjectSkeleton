using Silk.NET.SDL;

namespace TheAdventure;

public unsafe sealed class GameWindow : IDisposable
{
    private readonly Sdl _sdl;
    private IntPtr _window;
    private bool _disposed;

    public int Width { get; }
    public int Height { get; }

    public GameWindow(Sdl sdl)
    {
        _sdl = sdl;
        Width = 800;
        Height = 800;

        _window = (IntPtr)_sdl.CreateWindow(
            "The Adventure",
            Sdl.WindowposUndefined,
            Sdl.WindowposUndefined,
            Width,
            Height,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
        );

        if (_window == IntPtr.Zero)
        {
            var exception = _sdl.GetErrorAsException();
            if (exception != null)
            {
                throw exception;
            }

            throw new InvalidOperationException("Failed to create window.");
        }
    }

    public IntPtr CreateRenderer()
    {
        ThrowIfDisposed();

        var renderer = (IntPtr)_sdl.CreateRenderer((Window*)_window, -1, (uint)RendererFlags.Accelerated);
        if (renderer == IntPtr.Zero)
        {
            var exception = _sdl.GetErrorAsException();
            if (exception != null)
            {
                throw exception;
            }

            throw new InvalidOperationException("Failed to create renderer.");
        }

        return renderer;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        if (_window != IntPtr.Zero)
        {
            _sdl.DestroyWindow((Window*)_window);
            _window = IntPtr.Zero;
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(GameWindow));
        }
    }

    ~GameWindow()
    {
        if (_window != IntPtr.Zero)
        {
            _sdl.DestroyWindow((Window*)_window);
            _window = IntPtr.Zero;
        }
    }
}