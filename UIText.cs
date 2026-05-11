using System.Drawing;

namespace TheAdventure;

public class UIText
{
    public string Text { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int FontSize { get; set; }
    public Color Color { get; set; }
    public bool IsVisible { get; set; } = true;
    
    private int _cachedTextureId = -1;
    private string _cachedText = "";
    private int _cachedFontSize;
    private Color _cachedColor;
    
    public UIText(string text, int x, int y, int fontSize, Color color)
    {
        Text = text;
        X = x;
        Y = y;
        FontSize = fontSize;
        Color = color;
    }
    
    public void UpdateText(string newText)
    {
        if (newText != Text)
        {
            Text = newText;
            _cachedTextureId = -1; 
        }
    }
    
    public int GetOrCreateTexture(GameRenderer renderer)
    {
        if (_cachedTextureId != -1 && 
            _cachedText == Text && 
            _cachedFontSize == FontSize && 
            _cachedColor == Color)
            return _cachedTextureId;
        
        if (_cachedTextureId != -1)
            renderer.UnloadTexture(_cachedTextureId);
        
        _cachedTextureId = TextRenderer.RenderTextToTexture(renderer, Text, FontSize, Color);
        _cachedText = Text;
        _cachedFontSize = FontSize;
        _cachedColor = Color;
        return _cachedTextureId;
    }
}