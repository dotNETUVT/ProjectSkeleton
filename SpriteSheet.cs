using StbImageSharp;
using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

// AI-generated
public sealed unsafe class SpriteSheet : IDisposable
{
    private const byte ColorKeyR = 253;
    private const byte ColorKeyG = 77;
    private const byte ColorKeyB = 211;

    private readonly Sdl _sdl;
    private readonly Texture* _texture;

    private SpriteSheet(Sdl sdl, Texture* texture)
    {
        _sdl = sdl;
        _texture = texture;
    }

    public static SpriteSheet Load(Sdl sdl, Renderer* renderer, string path)
    {
        var imageBytes = File.ReadAllBytes(path);
        var image = ImageResult.FromMemory(imageBytes, ColorComponents.RedGreenBlue);
        Surface* surface;

        fixed (byte* pixels = image.Data)
        {
            surface = sdl.CreateRGBSurfaceFrom(
                pixels,
                image.Width,
                image.Height,
                24,
                image.Width * 3,
                0x000000FF,
                0x0000FF00,
                0x00FF0000,
                0);

            if (surface == null)
            {
                throw new InvalidOperationException($"Failed to create surface for sprite sheet: {path}");
            }
        }

        var colorKey = sdl.MapRGB(surface->Format, ColorKeyR, ColorKeyG, ColorKeyB);
        sdl.SetColorKey(surface, 1, colorKey);

        var texture = sdl.CreateTextureFromSurface(renderer, surface);
        sdl.FreeSurface(surface);

        if (texture == null)
        {
            throw new InvalidOperationException($"Failed to create texture for sprite sheet: {path}");
        }

        return new SpriteSheet(sdl, texture);
    }

    public void Draw(Renderer* renderer, int centerX, int centerY, Rectangle<int> source, int drawSize = CharacterSpriteFrames.DrawSize)
    {
        var destination = new Rectangle<int>(
            centerX - drawSize / 2,
            centerY - drawSize / 2,
            drawSize,
            drawSize);

        _sdl.RenderCopy(renderer, _texture, &source, &destination);
    }

    public void Dispose()
    {
        if (_texture != null)
        {
            _sdl.DestroyTexture(_texture);
        }
    }
}
// end AI-generated
