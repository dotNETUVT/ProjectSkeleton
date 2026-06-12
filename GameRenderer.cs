// AI-generated
using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private bool _disposed;

    public GameRenderer(Sdl sdl, GameWindow window)
    {
        _sdl = sdl;
        _renderer = window.CreateRenderer();
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
    }

    public (int Width, int Height) OutputSize
    {
        get
        {
            var width = 0;
            var height = 0;
            _sdl.GetRendererOutputSize(_renderer, ref width, ref height);
            return (width, height);
        }
    }

    public void Clear(Rgba color)
    {
        SetDrawColor(color);
        _sdl.RenderClear(_renderer);
    }

    public void Present()
    {
        _sdl.RenderPresent(_renderer);
    }

    public void FillRect(int x, int y, int width, int height, Rgba color)
    {
        SetDrawColor(color);
        var bottom = y + height;
        for (var currentY = y; currentY < bottom; ++currentY)
        {
            _sdl.RenderDrawLine(_renderer, x, currentY, x + width, currentY);
        }
    }

    public void DrawRect(int x, int y, int width, int height, Rgba color)
    {
        SetDrawColor(color);
        _sdl.RenderDrawLine(_renderer, x, y, x + width, y);
        _sdl.RenderDrawLine(_renderer, x + width, y, x + width, y + height);
        _sdl.RenderDrawLine(_renderer, x + width, y + height, x, y + height);
        _sdl.RenderDrawLine(_renderer, x, y + height, x, y);
    }

    public void DrawNumber(int x, int y, int value, int scale, Rgba color)
    {
        var text = value.ToString();
        for (var i = 0; i < text.Length; ++i)
        {
            DrawDigit(x + i * scale * 5, y, text[i] - '0', scale, color);
        }
    }

    public void DrawDigit(int x, int y, int digit, int scale, Rgba color)
    {
        var segments = digit switch
        {
            0 => "abcedf",
            1 => "bc",
            2 => "abged",
            3 => "abgcd",
            4 => "fgbc",
            5 => "afgcd",
            6 => "afgecd",
            7 => "abc",
            8 => "abcdefg",
            9 => "abfgcd",
            _ => string.Empty,
        };

        if (segments.Contains('a')) FillRect(x + scale, y, scale * 3, scale, color);
        if (segments.Contains('b')) FillRect(x + scale * 4, y + scale, scale, scale * 3, color);
        if (segments.Contains('c')) FillRect(x + scale * 4, y + scale * 5, scale, scale * 3, color);
        if (segments.Contains('d')) FillRect(x + scale, y + scale * 8, scale * 3, scale, color);
        if (segments.Contains('e')) FillRect(x, y + scale * 5, scale, scale * 3, color);
        if (segments.Contains('f')) FillRect(x, y + scale, scale, scale * 3, color);
        if (segments.Contains('g')) FillRect(x + scale, y + scale * 4, scale * 3, scale, color);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _sdl.DestroyRenderer(_renderer);
        _disposed = true;
    }

    private void SetDrawColor(Rgba color)
    {
        _sdl.SetRenderDrawColor(_renderer, color.R, color.G, color.B, color.A);
    }
}
// end AI-generated
