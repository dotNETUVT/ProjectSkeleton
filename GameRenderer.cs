using Silk.NET.Maths;
using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TheAdventure;

public class GameRenderer : IDisposable
{
    private readonly Sdl _sdl;
    private unsafe Renderer* _renderer;
    private readonly Dictionary<int, IntPtr> _textures;
    private int _nextTextureId;
    private bool _disposed;

    public GameRenderer(Sdl sdl, GameWindow window)
    {
        _sdl = sdl;
        _textures = new Dictionary<int, IntPtr>();
        _nextTextureId = 0;

        _sdl.SetHint(Sdl.HintRenderScaleQuality, "0");

        IntPtr rendererHandle = window.CreateRenderer();
        unsafe
        {
            _renderer = (Renderer*)rendererHandle;
            _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
        }
    }

    public int LoadTexture(string filePath)
    {
        byte[] pixelData;
        int width;
        int height;

        using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            using (Image<Rgba32> image = Image.Load<Rgba32>(fileStream))
            {
                width = image.Width;
                height = image.Height;
                pixelData = new byte[width * height * 4];
                image.CopyPixelDataTo(pixelData.AsSpan());
            }
        }

        IntPtr texturePointer;
        unsafe
        {
            fixed (byte* dataPointer = pixelData)
            {
                Surface* surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                    dataPointer, width, height, 8, width * 4, (uint)PixelFormatEnum.Rgba32);

                if (surface == null)
                {
                    throw new InvalidOperationException("Could not create SDL surface for: " + filePath);
                }

                Texture* texture = _sdl.CreateTextureFromSurface(_renderer, surface);
                _sdl.FreeSurface(surface);

                if (texture == null)
                {
                    throw new InvalidOperationException("Could not create SDL texture for: " + filePath);
                }

                texturePointer = (IntPtr)texture;
            }
        }

        int id = _nextTextureId;
        _nextTextureId++;
        _textures[id] = texturePointer;
        return id;
    }

    public void DrawTexture(int textureId, int x, int y, int width, int height)
    {
        if (!_textures.ContainsKey(textureId))
        {
            return;
        }
        IntPtr texturePointer = _textures[textureId];
        Rectangle<int> destination = new Rectangle<int>(x, y, width, height);
        unsafe
        {
            _sdl.RenderCopy(_renderer, (Texture*)texturePointer, (Rectangle<int>*)null, in destination);
        }
    }

    public void Clear(byte r, byte g, byte b)
    {
        unsafe
        {
            _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
            _sdl.RenderClear(_renderer);
        }
    }

    public void FillRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a = 255)
    {
        Rectangle<int> rect = new Rectangle<int>(x, y, w, h);
        unsafe
        {
            _sdl.SetRenderDrawColor(_renderer, r, g, b, a);
            _sdl.RenderFillRect(_renderer, in rect);
        }
    }

    public void Present()
    {
        unsafe
        {
            _sdl.RenderPresent(_renderer);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (IntPtr texturePointer in _textures.Values)
        {
            unsafe
            {
                _sdl.DestroyTexture((Texture*)texturePointer);
            }
        }
        _textures.Clear();

        unsafe
        {
            _sdl.DestroyRenderer(_renderer);
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}