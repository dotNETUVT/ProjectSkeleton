using System;
using Silk.NET.SDL;
using Silk.NET.Maths;

namespace Blackjack.Rendering;

public class ButtonRenderer : IRenderable
{
    private readonly TextRenderer _textRenderer;
    public string Text { get; set; }
    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }
    public Action OnClick { get; }
    
    public bool IsHovered { get; set; }
    public bool IsEnabled { get; set; } = true;

    public ButtonRenderer(TextRenderer textRenderer, string text, int x, int y, int width, int height, Action onClick)
    {
        _textRenderer = textRenderer;
        Text = text;
        X = x;
        Y = y;
        Width = width;
        Height = height;
        OnClick = onClick;
    }

    public bool Contains(int x, int y)
    {
        return x >= X && x <= X + Width &&
               y >= Y && y <= Y + Height;
    }

    public unsafe void Render(IntPtr rendererPtr, Sdl sdl)
    {
        if (!IsEnabled) return;

        var renderer = (Renderer*)rendererPtr;
        var bounds = new Rectangle<int>(X, Y, Width, Height);

        if (IsHovered)
        {
            sdl.SetRenderDrawColor(renderer, 219, 185, 51, 255); 
        }
        else
        {
            sdl.SetRenderDrawColor(renderer, 201, 162, 39, 255); 
        }
        sdl.RenderFillRect(renderer, ref bounds);

   
        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        sdl.RenderDrawRect(renderer, ref bounds);

        
        IntPtr textTexture = _textRenderer.GetTextTexture(Text, 20f, SixLabors.ImageSharp.Color.White);
        if (textTexture != IntPtr.Zero)
        {
            uint format;
            int access;
            int w, h;
            sdl.QueryTexture((Texture*)textTexture, &format, &access, &w, &h);

            int textX = X + (Width - w) / 2;
            int textY = Y + (Height - h) / 2;
            var textRect = new Rectangle<int>(textX, textY, w, h);

            sdl.RenderCopy(renderer, (Texture*)textTexture, null, ref textRect);
        }
    }
}

