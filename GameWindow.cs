using Silk.NET.SDL;
using System;

namespace NeonRider;

public unsafe class GameWindow
{
    private IntPtr _window;
    private Sdl _sdl;

    public GameWindow(Sdl sdl)
    {
        _sdl = sdl;
        _window = (IntPtr)sdl.CreateWindow(
            "The Adventure", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
        );

        if (_window == IntPtr.Zero)
        {
            throw new Exception("Failed to create window.");
        }
    }

    public IntPtr CreateRenderer()
    {
        return (IntPtr)_sdl.CreateRenderer((Window*)_window, -1, (uint)RendererFlags.Accelerated);
    }

    public void Destroy()
    {
        _sdl.DestroyWindow((Window*)_window);
    }
}