// AI-generated
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Silk.NET.SDL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Blackjack.Models;

namespace Blackjack.Rendering;

public class TextureManager : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;
    private readonly Dictionary<string, IntPtr> _textures = new();

    public TextureManager(Sdl sdl, IntPtr renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
    }

    public void LoadCards(string folderPath)
    {
        var files = Directory.GetFiles(folderPath, "*.png");
        foreach (var file in files)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            IntPtr texture = LoadTexture(file);
            if (texture != IntPtr.Zero)
            {
                _textures[name] = texture;
            }
        }
    }

    private unsafe IntPtr LoadTexture(string path)
    {
        using Image<Rgba32> image = Image.Load<Rgba32>(path);
        
        uint format = Sdl.PixelformatAbgr8888;
        IntPtr texture = (IntPtr)_sdl.CreateTexture(
            (Renderer*)_renderer, 
            format, 
            (int)TextureAccess.Static, 
            image.Width, 
            image.Height);

        if (texture == IntPtr.Zero) return IntPtr.Zero;

        if (!image.DangerousTryGetSinglePixelMemory(out Memory<Rgba32> memory))
        {
            var span = new Rgba32[image.Width * image.Height];
            image.CopyPixelDataTo(span);
            fixed (void* ptr = span)
            {
                _sdl.UpdateTexture((Texture*)texture, null, ptr, image.Width * 4);
            }
        }
        else
        {
            using var pin = memory.Pin();
            _sdl.UpdateTexture((Texture*)texture, null, pin.Pointer, image.Width * 4);
        }

        _sdl.SetTextureBlendMode((Texture*)texture, BlendMode.Blend);

        return texture;
    }

    public IntPtr GetCardTexture(Suit suit, Rank rank)
    {
        string suitName = suit.ToString().ToLower();
        string rankStr = rank switch
        {
            Rank.Jack => "J",
            Rank.Queen => "Q",
            Rank.King => "K",
            Rank.Ace => "A",
            _ => ((int)rank).ToString()
        };
        string name = $"{suitName}_{rankStr}";
        return _textures.GetValueOrDefault(name, IntPtr.Zero);
    }

    public unsafe void Dispose()
    {
        foreach (var texture in _textures.Values)
        {
            _sdl.DestroyTexture((Texture*)texture);
        }
        _textures.Clear();
    }
}
// end AI-generated

