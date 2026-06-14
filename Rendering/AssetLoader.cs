// AI-generated
using Silk.NET.SDL;
using StbImageSharp;

namespace HarvestRush.Rendering;

/// <summary>
/// Loads PNG sprites from the <c>assets/</c> folder into SDL textures, caching them by name.
/// Missing files resolve to <see cref="IntPtr.Zero"/> so the game can fall back to drawn shapes.
/// Owns the GPU textures and frees them on <see cref="Dispose"/>.
/// </summary>
public sealed class AssetLoader : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;
    private readonly string _assetDir;
    private readonly Dictionary<string, IntPtr> _textures = new();
    private bool _disposed;

    public AssetLoader(Sdl sdl, IntPtr renderer, string assetDir)
    {
        _sdl = sdl;
        _renderer = renderer;
        _assetDir = assetDir;
    }

    /// <summary>Returns the texture for a logical sprite name, loading it on first use.</summary>
    public IntPtr Get(string name)
    {
        if (_textures.TryGetValue(name, out IntPtr cached))
        {
            return cached;
        }

        string path = Path.Combine(_assetDir, name + ".png");
        IntPtr texture = IntPtr.Zero;
        if (File.Exists(path))
        {
            try
            {
                texture = Load(path);
            }
            catch (Exception ex)
            {
                // A bad sprite must never crash the game; fall back to a drawn shape.
                Console.Error.WriteLine($"[assets] failed to load '{name}.png': {ex.Message}");
            }
        }

        _textures[name] = texture;
        return texture;
    }

    private unsafe IntPtr Load(string path)
    {
        using FileStream stream = File.OpenRead(path);
        ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

        fixed (byte* pixels = image.Data)
        {
            // StbImage gives bytes in R,G,B,A order; on little-endian that is these masks.
            Surface* surface = _sdl.CreateRGBSurfaceFrom(
                pixels, image.Width, image.Height, 32, image.Width * 4,
                0x000000FFu, 0x0000FF00u, 0x00FF0000u, 0xFF000000u);

            if (surface == null)
            {
                return IntPtr.Zero;
            }

            Texture* texture = _sdl.CreateTextureFromSurface((Renderer*)_renderer, surface);
            _sdl.FreeSurface(surface);

            if (texture == null)
            {
                return IntPtr.Zero;
            }

            _sdl.SetTextureBlendMode(texture, BlendMode.Blend);
            return (IntPtr)texture;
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
            foreach (IntPtr texture in _textures.Values)
            {
                if (texture != IntPtr.Zero)
                {
                    _sdl.DestroyTexture((Texture*)texture);
                }
            }
        }

        _textures.Clear();
        _disposed = true;
    }
}
// end AI-generated
