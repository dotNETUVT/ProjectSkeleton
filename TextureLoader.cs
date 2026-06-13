using Silk.NET.Maths;
using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TheAdventure;

public static unsafe class TextureLoader
{
    public static Texture* LoadPngAsTextureOrNull(Sdl sdl, Renderer* renderer, string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return null;
            }

            using var image = Image.Load<Rgba32>(path);

            var tex = sdl.CreateTexture(
                renderer,
                (uint)PixelFormatEnum.Rgba32,
                (int)TextureAccess.Static,
                image.Width,
                image.Height
            );

            if (tex == null)
            {
                return null;
            }

            byte[] pixels = new byte[image.Width * image.Height * 4];
            image.CopyPixelDataTo(pixels);

            fixed (byte* pPixels = pixels)
            {
                int rc = sdl.UpdateTexture(tex, (Rectangle<int>*)null, pPixels, image.Width * 4);
                if (rc != 0)
                {
                    sdl.DestroyTexture(tex);
                    return null;
                }
            }

            sdl.SetTextureBlendMode(tex, BlendMode.Blend);
            return tex;
        }
        catch
        {
            return null;
        }
    }
}
