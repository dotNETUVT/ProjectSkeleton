// AI-generated
using Silk.NET.SDL;
using Silk.NET.Maths;
using StbImageSharp;

namespace SnakeGame;

// Loads a PNG into a GPU texture and draws it onto cells.
// Owns an unmanaged SDL texture, so it implements IDisposable to free it.
public sealed unsafe class Sprite : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Texture* _texture;
    private bool _disposed;

    public Sprite(Sdl sdl, Renderer* renderer, string path)
    {
        _sdl = sdl;

        // Decode the PNG to raw RGBA bytes (managed, cross-platform).
        ImageResult image = ImageResult.FromMemory(
            File.ReadAllBytes(path), ColorComponents.RedGreenBlueAlpha);

        fixed (byte* pixels = image.Data)
        {
            // Wrap the bytes in a temporary SDL surface (RGBA byte order),
            // upload it to a GPU texture, then free the surface.
            Surface* surface = sdl.CreateRGBSurfaceFrom(
                pixels, image.Width, image.Height, 32, image.Width * 4,
                0x000000FF, 0x0000FF00, 0x00FF0000, 0xFF000000);

            _texture = sdl.CreateTextureFromSurface(renderer, surface);
            sdl.FreeSurface(surface);
        }

        // Respect the alpha channel so transparent pixels show what's behind.
        sdl.SetTextureBlendMode(_texture, BlendMode.Blend);
    }

    // Stretch the whole texture into the destination rectangle (pixels).
    public void Draw(Renderer* renderer, Rectangle<int> destination)
    {
        _sdl.RenderCopy(renderer, _texture, (Rectangle<int>*)null, &destination);
    }

    // Draw rotated by `angle` degrees (clockwise) around the cell's center.
    public void Draw(Renderer* renderer, Rectangle<int> destination, double angle)
    {
        _sdl.RenderCopyEx(renderer, _texture, (Rectangle<int>*)null, &destination,
            angle, (Point*)null, RendererFlip.None);
    }


    public void Dispose()
    {
        if (_disposed) return;
        _sdl.DestroyTexture(_texture);
        _disposed = true;
    }
}
// end AI-generated
