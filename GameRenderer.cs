using System.Collections.Generic;
using System.Runtime.InteropServices;
using Silk.NET.SDL;

namespace TheAdventure;

[StructLayout(LayoutKind.Sequential)]
public struct SDLRect
{
    public int X;
    public int Y;
    public int W;
    public int H;
}

public class GameRenderer
{
    public struct TextureInfo
    {
        public int Width, Height;
    }
    
    private readonly Sdl _sdl;
    private readonly nint _renderer;
    private readonly Dictionary<int, nint> _textures = new();
    private readonly Dictionary<int, TextureInfo> _textureInfos = new();
    private int _nextId = 0;
    private int _windowWidth = 800;
    private int _windowHeight = 800;
    
    public unsafe GameRenderer(Sdl sdl, nint rendererPtr, int width, int height)
    {
        _sdl = sdl;
        _renderer = rendererPtr;
        _windowWidth = width;
        _windowHeight = height;
    }
    
    public void UpdateWindowSize(int width, int height)
    {
        _windowWidth = width;
        _windowHeight = height;
    }
    
    public int WindowWidth => _windowWidth;
    public int WindowHeight => _windowHeight;
    
    private unsafe void SetRenderDrawColor(byte r, byte g, byte b, byte a)
    {
        _sdl.SetRenderDrawColor((Renderer*)_renderer, r, g, b, a);
    }
    
    public unsafe int LoadTexture(string path, out TextureInfo info)
    {
        using var image = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgba32>(path);
        info = new TextureInfo { Width = image.Width, Height = image.Height };
        
        var data = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(data);
        
        fixed (byte* ptr = data)
        {
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                ptr, image.Width, image.Height, 32, image.Width * 4, 
                (uint)PixelFormatEnum.Rgba32);
            
            var texture = _sdl.CreateTextureFromSurface((Renderer*)_renderer, surface);
            _sdl.FreeSurface(surface);
            
            int id = _nextId++;
            _textures[id] = (nint)texture;
            _textureInfos[id] = info;
            return id;
        }
    }
    
    public unsafe int LoadTextureFromPath(string fullPath, out TextureInfo info)
    {
        using var image = SixLabors.ImageSharp.Image.Load<SixLabors.ImageSharp.PixelFormats.Rgba32>(fullPath);
        info = new TextureInfo { Width = image.Width, Height = image.Height };
        
        var data = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(data);
        
        fixed (byte* ptr = data)
        {
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(
                ptr, image.Width, image.Height, 32, image.Width * 4, 
                (uint)PixelFormatEnum.Rgba32);
            
            var texture = _sdl.CreateTextureFromSurface((Renderer*)_renderer, surface);
            _sdl.FreeSurface(surface);
            
            int id = _nextId++;
            _textures[id] = (nint)texture;
            _textureInfos[id] = info;
            return id;
        }
    }
    
    public unsafe int LoadTextureFromMemory(byte[] rgbaData, int width, int height)
    {
        fixed (byte* ptr = rgbaData)
        {
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(ptr, width, height, 32, width * 4, 
                (uint)PixelFormatEnum.Rgba32);
            var texture = _sdl.CreateTextureFromSurface((Renderer*)_renderer, surface);
            _sdl.FreeSurface(surface);
            int id = _nextId++;
            _textures[id] = (nint)texture;
            _textureInfos[id] = new TextureInfo { Width = width, Height = height };
            return id;
        }
    }
    
    public void UnloadTexture(int textureId)
    {
        if (_textures.TryGetValue(textureId, out var texPtr))
        {
            unsafe { _sdl.DestroyTexture((Texture*)texPtr); }
            _textures.Remove(textureId);
            _textureInfos.Remove(textureId);
        }
    }
    
    public unsafe void DrawTexture(int textureId, int x, int y, int width, int height)
    {
        if (!_textures.TryGetValue(textureId, out var texturePtr))
            return;
        
        if (width <= 0) width = 1;
        if (height <= 0) height = 1;
        
        var destRect = new SDLRect { X = x, Y = y, W = width, H = height };
        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texturePtr, null, (Silk.NET.Maths.Rectangle<int>*)&destRect);
    }
    
    public unsafe void DrawTexture(int textureId, int srcX, int srcY, int srcW, int srcH, int dstX, int dstY, int dstW, int dstH)
    {
        if (!_textures.TryGetValue(textureId, out var texturePtr))
            return;
        
        var srcRect = new SDLRect { X = srcX, Y = srcY, W = srcW, H = srcH };
        var destRect = new SDLRect { X = dstX, Y = dstY, W = dstW, H = dstH };
        
        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texturePtr, 
            (Silk.NET.Maths.Rectangle<int>*)&srcRect, 
            (Silk.NET.Maths.Rectangle<int>*)&destRect);
    }
    
    public unsafe void DrawTextureColored(int textureId, int x, int y, int width, int height, byte r, byte g, byte b, byte a)
    {
        if (!_textures.TryGetValue(textureId, out var texturePtr))
            return;
        
        if (width <= 0) width = 1;
        if (height <= 0) height = 1;
        
        _sdl.SetTextureColorMod((Texture*)texturePtr, r, g, b);
        _sdl.SetTextureAlphaMod((Texture*)texturePtr, a);
        
        var destRect = new SDLRect { X = x, Y = y, W = width, H = height };
        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texturePtr, null, (Silk.NET.Maths.Rectangle<int>*)&destRect);
        
        _sdl.SetTextureColorMod((Texture*)texturePtr, 255, 255, 255);
        _sdl.SetTextureAlphaMod((Texture*)texturePtr, 255);
    }
    
    public unsafe void DrawFilledRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a)
    {
        SetRenderDrawColor(r, g, b, a);
        var rect = new SDLRect { X = x, Y = y, W = w, H = h };
        _sdl.RenderFillRect((Renderer*)_renderer, (Silk.NET.Maths.Rectangle<int>*)&rect);
    }
    
    public unsafe void DrawRect(int x, int y, int w, int h, byte r, byte g, byte b, byte a)
    {
        SetRenderDrawColor(r, g, b, a);
        var rect = new SDLRect { X = x, Y = y, W = w, H = h };
        _sdl.RenderDrawRect((Renderer*)_renderer, (Silk.NET.Maths.Rectangle<int>*)&rect);
    }
    // AI-generated
    public unsafe void DrawTextureRotated(int textureId, int srcX, int srcY, int srcW, int srcH, 
                                      int dstX, int dstY, int dstW, int dstH, float angleRad)
    {
        if (!_textures.TryGetValue(textureId, out var texturePtr))
            return;
        
        var srcRect = new SDLRect { X = srcX, Y = srcY, W = srcW, H = srcH };
        var destRect = new SDLRect { X = dstX, Y = dstY, W = dstW, H = dstH };
        var center = new Silk.NET.SDL.Point { X = dstW / 2, Y = dstH / 2 };
        double angleDeg = angleRad * (180.0 / Math.PI);
        
        _sdl.RenderCopyEx((Renderer*)_renderer, (Texture*)texturePtr, 
            (Silk.NET.Maths.Rectangle<int>*)&srcRect,
            (Silk.NET.Maths.Rectangle<int>*)&destRect,
            angleDeg, &center, RendererFlip.None);
    }
    
    public unsafe void DrawTextureFlipped(int textureId, int srcX, int srcY, int srcW, int srcH, 
                                      int dstX, int dstY, int dstW, int dstH, bool flipHorizontally,
                                      byte colorR = 255, byte colorG = 255, byte colorB = 255, byte colorA = 255)
    {
        if (!_textures.TryGetValue(textureId, out var texturePtr))
            return;
        
        var srcRect = new SDLRect { X = srcX, Y = srcY, W = srcW, H = srcH };
        var destRect = new SDLRect { X = dstX, Y = dstY, W = dstW, H = dstH };
        var flip = flipHorizontally ? RendererFlip.Horizontal : RendererFlip.None;
        
        if (colorR != 255 || colorG != 255 || colorB != 255 || colorA != 255)
        {
            _sdl.SetTextureColorMod((Texture*)texturePtr, colorR, colorG, colorB);
            _sdl.SetTextureAlphaMod((Texture*)texturePtr, colorA);
        }
        
        _sdl.RenderCopyEx((Renderer*)_renderer, (Texture*)texturePtr, 
            (Silk.NET.Maths.Rectangle<int>*)&srcRect,
            (Silk.NET.Maths.Rectangle<int>*)&destRect,
            0, null, flip);
        
        if (colorR != 255 || colorG != 255 || colorB != 255 || colorA != 255)
        {
            _sdl.SetTextureColorMod((Texture*)texturePtr, 255, 255, 255);
            _sdl.SetTextureAlphaMod((Texture*)texturePtr, 255);
        }
    }// end AI-generated
    
    public unsafe void Render(GameLogic logic, Renderer* rendererPtr)
    {
        SetRenderDrawColor(0, 0, 0, 255);
        _sdl.RenderClear(rendererPtr);
        
        int bgTexId = logic.BackgroundTextureId;
        if (bgTexId != -1 && _textureInfos.TryGetValue(bgTexId, out var bgInfo))
        {
            var camera = logic.CurrentCamera;
            float worldW = logic.WorldWidthConst;
            float worldH = logic.WorldHeightConst;
            float texW = bgInfo.Width;
            float texH = bgInfo.Height;
            
            float scaleBgX = texW / worldW;
            float scaleBgY = texH / worldH;
            int srcX = (int)(camera.X * scaleBgX);
            int srcY = (int)(camera.Y * scaleBgY);
            int srcW = (int)(camera.ViewWidth * scaleBgX);
            int srcH = (int)(camera.ViewHeight * scaleBgY);
            
            srcX = Math.Max(0, Math.Min(srcX, (int)texW - 1));
            srcY = Math.Max(0, Math.Min(srcY, (int)texH - 1));
            srcW = Math.Min(srcW, (int)texW - srcX);
            srcH = Math.Min(srcH, (int)texH - srcY);
            
            if (srcW > 0 && srcH > 0)
            {
                DrawTexture(bgTexId, srcX, srcY, srcW, srcH, 0, 0, _windowWidth, _windowHeight);
            }
        }
        
        foreach (var obj in logic.GetAllRenderables())
        {
            if (obj.TextureId == -1) continue;
            
            int dstX = obj.DstX;
            int dstY = obj.DstY;
            int dstW = obj.DstW;
            int dstH = obj.DstH;
            
            if (dstW < 1) dstW = 1;
            if (dstH < 1) dstH = 1;
            
            bool useColorMod = (obj.ColorModR != 255 || obj.ColorModG != 255 || obj.ColorModB != 255 || obj.ColorModA != 255);
            // AI-generated
            if (obj.FlipHorizontal)
            {
                if (useColorMod)
                {
                    DrawTextureFlipped(obj.TextureId, obj.SrcX, obj.SrcY, obj.SrcW, obj.SrcH,
                                       dstX, dstY, dstW, dstH, true,
                                       obj.ColorModR, obj.ColorModG, obj.ColorModB, obj.ColorModA);
                }
                else
                {
                    DrawTextureFlipped(obj.TextureId, obj.SrcX, obj.SrcY, obj.SrcW, obj.SrcH,
                                       dstX, dstY, dstW, dstH, true);
                }
            }
            else if (Math.Abs(obj.Rotation) > 0.01f)
            {
                DrawTextureRotated(obj.TextureId, obj.SrcX, obj.SrcY, obj.SrcW, obj.SrcH,
                                   dstX, dstY, dstW, dstH, obj.Rotation);
            }
            else
            {
                if (useColorMod)
                {
                    DrawTextureColored(obj.TextureId, dstX, dstY, dstW, dstH,
                                       obj.ColorModR, obj.ColorModG, obj.ColorModB, obj.ColorModA);
                }
                else
                {
                    DrawTexture(obj.TextureId, obj.SrcX, obj.SrcY, obj.SrcW, obj.SrcH,
                                dstX, dstY, dstW, dstH);
                }
            }// end AI-generated
        }
        
        foreach (var uiText in logic.GetUITexts())
        {
            if (!uiText.IsVisible) continue;
            int texId = uiText.GetOrCreateTexture(this);
            if (texId != -1 && _textureInfos.TryGetValue(texId, out var texInfo))
            {
                DrawTexture(texId, uiText.X, uiText.Y, texInfo.Width, texInfo.Height);
            }
        }
        
        var healthBar = logic.GetHealthBar();
        if (healthBar != null)
        {
            healthBar.Draw(this, logic.GetPlayerHealth(), logic.GetPlayerMaxHealth());
        }
        
        logic.DrawUpgradeMenu(this);
        logic.DrawSettingsMenu(this);
        logic.DrawResultsMenu(this);
    }
    
    public unsafe void RenderMenu(MenuSystem menu, GameLogic logic, InputLogic input, int windowWidth, int windowHeight)
    {
        SetRenderDrawColor(0, 0, 0, 255);
        _sdl.RenderClear((Renderer*)_renderer);
        menu.Draw(this, logic, input, windowWidth, windowHeight);
        _sdl.RenderPresent((Renderer*)_renderer);
    }
    
    public bool TryGetTextureSize(int textureId, out int width, out int height)
    {
        if (_textureInfos.TryGetValue(textureId, out var info))
        {
            width = info.Width;
            height = info.Height;
            return true;
        }
        width = 0;
        height = 0;
        return false;
    }
}
