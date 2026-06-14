using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class GameRenderer
{
    public const int CellSize = 40;

    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;

    public GameRenderer(Sdl sdl, IntPtr renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
    }

    // AI-generated
    // Fills one grid cell with a colour. SDL works in pixels, so I multiply the
    // grid position by the cell size to get the pixel rectangle to draw.
    public void FillCell(int gridX, int gridY, byte red, byte green, byte blue)
    {
        unsafe
        {
            var renderer = (Renderer*)_renderer;
            _sdl.SetRenderDrawColor(renderer, red, green, blue, 255);
            var rect = new Rectangle<int>(gridX * CellSize, gridY * CellSize, CellSize, CellSize);
            _sdl.RenderFillRect(renderer, ref rect);
        }
    }
    // end AI-generated

    public void Clear(byte red, byte green, byte blue)
    {
        unsafe
        {
            var renderer = (Renderer*)_renderer;
            _sdl.SetRenderDrawColor(renderer, red, green, blue, 255);
            _sdl.RenderClear(renderer);
        }
    }

    public void Present()
    {
        unsafe
        {
            _sdl.RenderPresent((Renderer*)_renderer);
        }
    }
}
