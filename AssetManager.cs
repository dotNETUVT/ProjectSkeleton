using System;
using System.Collections.Generic;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Silk.NET.SDL;

namespace NutriQuest;

public unsafe class AssetManager : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _renderer;

    public IntPtr PlayerTexture { get; private set; }
    public IntPtr FloorTexture { get; private set; }
    public IntPtr BossTexture { get; private set; }
    public IntPtr GoodFoodTexture { get; private set; }
    public IntPtr Mob1Texture { get; private set; }
    public IntPtr Mob2Texture { get; private set; }
    public IntPtr SwordTexture { get; private set; }

    // AI-generated
    public static readonly string[][] PixelFont = new string[][] 
    {
        new string[] { "111", "101", "101", "101", "111" }, // 0
        new string[] { "010", "110", "010", "010", "111" }, // 1
        new string[] { "111", "001", "111", "100", "111" }, // 2
        new string[] { "111", "001", "111", "001", "111" }, // 3
        new string[] { "101", "101", "111", "001", "001" }, // 4
        new string[] { "111", "100", "111", "001", "111" }, // 5
        new string[] { "111", "100", "111", "101", "111" }, // 6
        new string[] { "111", "001", "001", "001", "001" }, // 7
        new string[] { "111", "101", "111", "101", "111" }, // 8
        new string[] { "111", "101", "111", "001", "111" }  // 9
    };

    public static readonly Dictionary<char, string[]> LetterFont = new()
    {
        {'P', new string[] {"111", "101", "111", "100", "100"}},
        {'L', new string[] {"100", "100", "100", "100", "111"}},
        {'A', new string[] {"111", "101", "111", "101", "101"}},
        {'Y', new string[] {"101", "101", "111", "010", "010"}},
        {'M', new string[] {"101", "111", "101", "101", "101"}},
        {'E', new string[] {"111", "100", "111", "100", "111"}},
        {'N', new string[] {"111", "101", "101", "101", "101"}},
        {'U', new string[] {"101", "101", "101", "101", "111"}},
        {'G', new string[] {"111", "100", "101", "101", "111"}},
        {'I', new string[] {"111", "010", "010", "010", "111"}},
        {'B', new string[] {"110", "101", "111", "101", "111"}},
        {'S', new string[] {"111", "100", "111", "001", "111"}},
        {'F', new string[] {"111", "100", "110", "100", "100"}},
        {'X', new string[] {"101", "101", "010", "101", "101"}}
    };
    // end AI-generated

    public AssetManager(Sdl sdl, IntPtr renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
    }

    public void LoadAssets()
    {
        PlayerTexture = LoadTexture("assets/player.png");
        FloorTexture = LoadTexture("assets/Wood Floor.png");
        BossTexture = LoadTexture("assets/boss.png");
        GoodFoodTexture = LoadTexture("assets/goodfood.png");
        Mob1Texture = LoadTexture("assets/mob1.png");
        Mob2Texture = LoadTexture("assets/mob2.png");
        SwordTexture = LoadTexture("assets/sword.png");
    }

    private IntPtr LoadTexture(string path)
    {
        if (!File.Exists(path))
        {
            throw new Exception($"Could not find game asset at {path}");
        }

        using var image = Image.Load<Rgba32>(path);
        byte[] pixelData = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixelData);

        IntPtr texture = (IntPtr)_sdl.CreateTexture(
            (Renderer*)_renderer,
            (uint)Sdl.PixelformatAbgr8888,
            (int)TextureAccess.Static,
            image.Width,
            image.Height
        );

        fixed (byte* ptr = pixelData)
        {
            _sdl.UpdateTexture((Texture*)texture, null, ptr, image.Width * 4);
        }
        
        _sdl.SetTextureBlendMode((Texture*)texture, BlendMode.Blend);
        return texture;
    }

    public void Dispose()
    {
        if (PlayerTexture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)PlayerTexture);
        if (FloorTexture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)FloorTexture);
        if (BossTexture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)BossTexture);
        if (GoodFoodTexture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)GoodFoodTexture);
        if (Mob1Texture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)Mob1Texture);
        if (Mob2Texture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)Mob2Texture);
        if (SwordTexture != IntPtr.Zero) _sdl.DestroyTexture((Texture*)SwordTexture);
    }
}