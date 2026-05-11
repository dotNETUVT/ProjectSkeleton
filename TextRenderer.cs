using System;
using System.IO;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using Color = System.Drawing.Color;

namespace TheAdventure;

public static class TextRenderer
{
    private static Font? _font;
    private static bool _fontLoaded = false;
    
    private static void EnsureFontLoaded()
    {
        if (_fontLoaded) return;
        
        string fontPath = "";
        if (!File.Exists(fontPath))
        {
            try
            {
                var systemFonts = SystemFonts.Collection;
                var family = systemFonts.Get("Arial");
                _font = family.CreateFont(14, FontStyle.Regular);
            }
            catch
            {
                _font = null;
            }
        }
        else
        {
            var collection = new FontCollection();
            var family = collection.Add(fontPath);
            _font = family.CreateFont(14, FontStyle.Regular);
        }
        _fontLoaded = true;
    }
    // AI-generated
    public static int RenderTextToTexture(GameRenderer renderer, string text, int fontSize, Color color)
    {
        EnsureFontLoaded();
        if (_font == null)
            throw new Exception("Font not loaded.");
        
        var font = new Font(_font.Family, fontSize, FontStyle.Regular);
        
        var textOptions = new TextOptions(font)
        {
            WrappingLength = 0,
            Dpi = 96
        };
        var size = TextMeasurer.MeasureSize(text, textOptions);
        int width = (int)Math.Ceiling(size.Width);
        int height = (int)Math.Ceiling(size.Height);
        if (width < 1) width = 1;
        if (height < 1) height = 1;
        
        using var image = new Image<Rgba32>(width, height);
        image.Mutate(ctx => ctx.BackgroundColor(SixLabors.ImageSharp.Color.Transparent));
        
        var brush = new SolidBrush(SixLabors.ImageSharp.Color.FromRgba(color.R, color.G, color.B, color.A));
        var origin = new PointF(0, 0);
        image.Mutate(ctx => ctx.DrawText(text, font, brush, origin));
        
        var data = new byte[width * height * 4];
        image.CopyPixelDataTo(data);
        
        int textureId = renderer.LoadTextureFromMemory(data, width, height);
        return textureId;
    }// end AI-generated
}