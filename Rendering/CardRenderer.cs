using System;
using Silk.NET.SDL;
using Silk.NET.Maths;
using Blackjack.Models;
using Blackjack.Game;

namespace Blackjack.Rendering;

public class CardRenderer : IRenderable
{
    private readonly TextureManager _textureManager;
    public Card Card { get; }
    public bool IsHidden { get; set; }
    
    // Animation properties
    private double _animationTime;
    private readonly int _startX;
    private readonly int _startY;
    public int TargetX { get; set; }
    public int TargetY { get; set; }

    public CardRenderer(TextureManager textureManager, Card card, int startX, int startY, int targetX, int targetY, bool isHidden = false)
    {
        _textureManager = textureManager;
        Card = card;
        _startX = startX;
        _startY = startY;
        TargetX = targetX;
        TargetY = targetY;
        IsHidden = isHidden;
        _animationTime = 0;
    }

    public void Update(double deltaTime)
    {
        if (_animationTime < GameSettings.AnimationDuration)
        {
            _animationTime += deltaTime;
            if (_animationTime > GameSettings.AnimationDuration)
                _animationTime = GameSettings.AnimationDuration;
        }
    }

    public unsafe void Render(IntPtr rendererPtr, Sdl sdl)
    {
        var renderer = (Renderer*)rendererPtr;
        
   
        double progress = _animationTime / GameSettings.AnimationDuration;
        int currentX = (int)(_startX + (TargetX - _startX) * progress);
        int currentY = (int)(_startY + (TargetY - _startY) * progress);
        
        int width = 80;
        int height = 120;
        var rect = new Rectangle<int>(currentX, currentY, width, height);

        if (IsHidden)
        {
         
            sdl.SetRenderDrawColor(renderer, 26, 58, 107, 255); 
            sdl.RenderFillRect(renderer, ref rect);
            
           
            sdl.SetRenderDrawColor(renderer, 201, 162, 39, 255); 
            sdl.RenderDrawRect(renderer, ref rect);
        }
        else
        {
            IntPtr texturePtr = _textureManager.GetCardTexture(Card.Suit, Card.Rank);
            if (texturePtr != IntPtr.Zero)
            {
                var dstRect = new Rectangle<int>(currentX, currentY, width, height);
                sdl.RenderCopy(renderer, (Texture*)texturePtr, null, ref dstRect);
            }
        }
    }
}

