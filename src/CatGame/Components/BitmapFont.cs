using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CatGame.Components;

/// <summary>Renders text from a PNG atlas (16 columns, printable ASCII 32–126).</summary>
public class BitmapFont
{
    private readonly Texture2D _atlas;
    private readonly int _charW;
    private readonly int _charH;
    private const int Cols = 16;

    public BitmapFont(Texture2D atlas, int charW, int charH)
    {
        _atlas = atlas;
        _charW = charW;
        _charH = charH;
    }

    public void Draw(SpriteBatch sb, string text, Vector2 position, Color color, float scale = 1f)
    {
        float x = position.X;
        int sw = (int)(_charW * scale);
        int sh = (int)(_charH * scale);

        foreach (char c in text)
        {
            int idx = c - 32;
            if (idx < 0 || idx >= 95) { x += sw; continue; }
            var src  = new Rectangle((idx % Cols) * _charW, (idx / Cols) * _charH, _charW, _charH);
            sb.Draw(_atlas, new Rectangle((int)x, (int)position.Y, sw, sh), src, color);
            x += sw;
        }
    }

    public int MeasureWidth(string text, float scale = 1f) =>
        (int)(text.Length * _charW * scale);
}
