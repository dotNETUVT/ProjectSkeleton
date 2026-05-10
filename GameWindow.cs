using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class GameWindow : IDisposable
{
    private readonly Sdl _sdl;
    private IntPtr _window;
    private bool _disposed;

    public int Width { get; private set; }
    public int Height { get; private set; }

    public GameWindow(Sdl sdl, int width, int height, string title = "Minesweeper")
    {
        _sdl = sdl;
        Width = width;
        Height = height;

        _window = (IntPtr)
            sdl.CreateWindow(
                title,
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                width,
                height,
                (uint)(WindowFlags.Resizable | WindowFlags.AllowHighdpi)
            );

        if (_window == IntPtr.Zero)
        {
            var ex = sdl.GetErrorAsException();
            throw new SdlInitializationException(ex?.Message ?? "Failed to create window.");
        }
    }

    public IntPtr CreateRenderer()
    {
        var renderer = (IntPtr)
            _sdl.CreateRenderer((Window*)_window, -1, (uint)RendererFlags.Accelerated);

        if (renderer != IntPtr.Zero)
        {
            return renderer;
        }
        var ex = _sdl.GetErrorAsException();
        throw new SdlInitializationException(ex?.Message ?? "Failed to create renderer.");
    }

    public void UpdateSize(int w, int h)
    {
        Width = w;
        Height = h;
    }

    private void ReleaseUnmanagedResources()
    {
        if (_window != IntPtr.Zero)
        {
            _sdl.DestroyWindow((Window*)_window);
            _window = IntPtr.Zero;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        ReleaseUnmanagedResources();
        GC.SuppressFinalize(this);
    }

    ~GameWindow() => ReleaseUnmanagedResources();
}
