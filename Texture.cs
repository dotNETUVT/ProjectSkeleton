using Silk.NET.SDL;
using StbImageSharp;

namespace TheAdventure;

//wrapper la SDL_Texture. incarca PNG prin StbImageSharp.
//implementeaza IDisposable pentru eliberare determinista a texturilor

//Clasa implementata 100% folosing GenAI
public sealed class Texture : IDisposable
{
    private readonly Sdl _sdl;
    private unsafe Silk.NET.SDL.Texture* _texture;
    private bool _disposed;

    public int Width { get; }
    public int Height { get; }

    // Raw pointer SDL needs for RenderCopy / RenderCopyEx.
    public unsafe Silk.NET.SDL.Texture* Handle => _texture;

    public unsafe Texture(Sdl sdl, Renderer* renderer, string path)
    {
        _sdl = sdl;

        // Decode the PNG into a flat byte array in RGBA order (4 bytes per pixel).
        var img = ImageResult.FromMemory(File.ReadAllBytes(path), ColorComponents.RedGreenBlueAlpha);
        Width = img.Width;
        Height = img.Height;

        // ABGR8888 in SDL's naming is actually RGBA in memory order on a little-endian
        // CPU — which is what stb_image gave us. Static access = we upload pixels once
        // and never modify them after.
        _texture = sdl.CreateTexture(
            renderer,
            (uint)PixelFormatEnum.Abgr8888,
            (int)TextureAccess.Static,
            Width,
            Height);

        if (_texture == null)
        {
            throw new InvalidOperationException($"Failed to create SDL texture for {path}.");
        }

        // Pin the managed byte[] while SDL copies it. Pitch = bytes per row = width * 4.
        fixed (byte* pixels = img.Data)
        {
            sdl.UpdateTexture(_texture, null, pixels, Width * 4);
        }

        // Enable alpha blending so transparent PNG pixels stay transparent on draw.
        sdl.SetTextureBlendMode(_texture, BlendMode.Blend);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        unsafe
        {
            if (_texture != null)
            {
                _sdl.DestroyTexture(_texture);
                _texture = null;
            }
        }
        GC.SuppressFinalize(this);
    }

    // Finalizer as a safety net in case someone forgets to Dispose.
    // Real cleanup should happen via Dispose so it's deterministic.
    ~Texture()
    {
        Dispose();
    }
}
