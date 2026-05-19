using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DungeonSnake.Rendering;

public sealed unsafe class SdlTexture : IDisposable
{
    private const uint PixelFormatRgba32 = 376840196;
    private const int TextureAccessStatic = 0;

    private readonly Sdl _sdl;

    public SdlTexture(Sdl sdl, Renderer* renderer, string path)
    {
        _sdl = sdl;

        using var image = Image.Load<Rgba32>(path);
        Texture = CreateTexture(sdl, renderer, image, path);
    }

    public SdlTexture(Sdl sdl, Renderer* renderer, Image<Rgba32> image)
    {
        _sdl = sdl;
        Texture = CreateTexture(sdl, renderer, image, "text texture");
    }

    public Texture* Texture { get; private set; }

    public int Width { get; private set; }

    public int Height { get; private set; }

    public void Dispose()
    {
        if (Texture != null)
        {
            _sdl.DestroyTexture(Texture);
            Texture = null;
        }
    }

    private Texture* CreateTexture(Sdl sdl, Renderer* renderer, Image<Rgba32> image, string name)
    {
        Width = image.Width;
        Height = image.Height;

        var texture = sdl.CreateTexture(renderer, PixelFormatRgba32, TextureAccessStatic, Width, Height);
        if (texture == null)
        {
            throw SdlFailure(sdl, $"Failed to create texture for {name}.");
        }

        sdl.SetTextureBlendMode(texture, BlendMode.Blend);

        // ImageSharp gives RGBA pixels; SDL needs the raw bytes uploaded.
        var pixels = new byte[Width * Height * 4];
        image.CopyPixelDataTo(pixels);
        fixed (byte* pixelPointer = pixels)
        {
            if (sdl.UpdateTexture(texture, null, pixelPointer, Width * 4) < 0)
            {
                throw SdlFailure(sdl, $"Failed to upload texture for {name}.");
            }
        }

        return texture;
    }

    private static Exception SdlFailure(Sdl sdl, string fallbackMessage)
    {
        return (Exception?)sdl.GetErrorAsException() ?? new InvalidOperationException(fallbackMessage);
    }
}
