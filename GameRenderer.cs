using Silk.NET.SDL;
using Silk.NET.Maths;
using System;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.Fonts;

using System.IO;
using System.Text.Json;

namespace NeonRider;

public unsafe class GameRenderer
{
    private Sdl _sdl;
    private IntPtr _renderer;

    private Font _uiFont;

    private IntPtr _treeTexture;
    private IntPtr _sunTexture;

    private IntPtr _coinTexture;
    private AnimatedConfig _coinConfig;

    private IntPtr _bikeTexture;
    private BikeConfig _bikeConfig;

    private const int ScreenWidth = 800;
    private const int ScreenHeight = 800;

    public GameRenderer(Sdl sdl, GameWindow gameWindow)
    {
        _sdl = sdl;
        _renderer = gameWindow.CreateRenderer();
        _sdl.RenderSetVSync((Renderer*)_renderer, 1);

        _sdl.SetRenderDrawBlendMode((Renderer*)_renderer, BlendMode.Blend);

        // Coin
        string coinJson = File.ReadAllText("assets/coin.json");
        _coinConfig = JsonSerializer.Deserialize<AnimatedConfig>(coinJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        }) ?? throw new Exception("Failed to load coin config.");

        _coinTexture = LoadTexture($"assets/{_coinConfig.FileName}");

        // Font
        var collection = new FontCollection();
        var family = collection.Add("assets/audiowideFont.ttf");
        _uiFont = family.CreateFont(24, FontStyle.Regular);

        // Bike
        string json = File.ReadAllText("assets/bike.json");
        _bikeConfig = JsonSerializer.Deserialize<BikeConfig>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new Exception("Failed to load bike config.");

        _bikeTexture = LoadTexture($"assets/{_bikeConfig.FileName}");

        // Remaining textures
        _sunTexture = LoadTexture("assets/gimp_sun2.png");
        _treeTexture = LoadTexture("assets/palm_tree.png");
    }

    public void RenderGrid(double scrollOffset, double playerX)
    {
        /* 
        Grid is made of - vertical magenta lines converging to the Vanishing Point (VP) that are *fixed*
                        - horizontal cyan lines that "move" to give the illusion of going forward

        Shifting the bottom ends of the road gives the illusion of steering
        (Shifting the vanishing point makes it looks like we are turning our head left/right which isn't helpful)
        */
        
        var r = (Renderer*)_renderer;
        int horizonY = ScreenHeight / 2 - 50;

        // 1. Clear screen
        _sdl.SetRenderDrawColor(r, 15, 5, 25, 255);
        _sdl.RenderClear(r);

        // 1.5 Draw the Sunset
        int sunSize = 200; 
        int sunX = (ScreenWidth / 2) - (sunSize / 2);
        int sunY = horizonY - (sunSize / 2) - 50;

        Rectangle<int> sunRect = new Rectangle<int>(sunX, sunY, sunSize, sunSize);
        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)_sunTexture, null, ref sunRect);

        // 2. Vertical Magenta Lines
        _sdl.SetRenderDrawColor(r, 255, 0, 255, 255);

        int vanishingPointX = ScreenWidth / 2;

        int numVerticalLines = 10;

        // Calculate spacing needed to fit inside the cyan road (otherwise they cover thw whole screen)
        double spacing = GameLogic.RoadWidth / numVerticalLines;

        for (int i = -numVerticalLines; i <= numVerticalLines; i++)
        {
            int bottomX = (ScreenWidth / 2) + (int)(i * spacing) - (int)playerX;
            _sdl.RenderDrawLine(r, vanishingPointX, horizonY, bottomX, ScreenHeight);
        }

        // 3. Horizontal Cyan Lines
        _sdl.SetRenderDrawColor(r, 0, 255, 255, 255);

        double maxZ = 2000.0;
        double minZ = 1.0;

        for (double z = minZ; z < maxZ; z += 10.0)
        {
            double actualZ = z - scrollOffset;
            if (actualZ < minZ) actualZ += maxZ;

            int y = horizonY + (int)(4000.0 / actualZ);

            if (y > horizonY && y <= ScreenHeight)
            {
                double t = (double)(y - horizonY) / (ScreenHeight - horizonY);
                int roadHalfWidth = (int)(GameLogic.RoadWidth * t);

                int currentCenterX = vanishingPointX - (int)(playerX * t);

                int startX = currentCenterX - roadHalfWidth;
                int endX = currentCenterX + roadHalfWidth;

                _sdl.RenderDrawLine(r, startX, y, endX, y);
            }
        }

        // ++++++++++++++++++++++++
        // +++++ AI-generated +++++
        // ++++++++++++++++++++++++

        // 4. The Fog Overlay
        // Fog helps blur the cyan lines. Otherwise they look like a trapezoid near the horizon
        int fogHeight = 120;
        for (int i = 0; i < fogHeight; i++)
        {
            int y = horizonY + i;
            double fogPercentage = 1.0 - ((double)i / fogHeight);
            byte fogAlpha = (byte)(255.0 * fogPercentage);
            _sdl.SetRenderDrawColor(r, 15, 5, 25, fogAlpha);
            _sdl.RenderDrawLine(r, 0, y, ScreenWidth, y);
        }

        // 5. Neon Glowing Horizon fading from yellow to pink
        int glowThickness = 8; 

        for (int i = -glowThickness; i <= glowThickness; i++)
        {
            int y = horizonY + i;

            double distance = Math.Abs(i) / (double)glowThickness;

            byte red = 255;
            // Green fades out as we get further from the center
            byte green = (byte)(255 * (1.0 - distance));
            // Blue fades in as we get further from the center
            byte blue = (byte)(255 * distance);

            // Alpha fades from solid (255) at the core to transparent (0) at the edges
            byte alpha = (byte)(255 * (1.0 - distance));

            _sdl.SetRenderDrawColor(r, red, green, blue, alpha);
            _sdl.RenderDrawLine(r, 0, y, ScreenWidth, y);
        }

        // ++++++++++++++++++++++++++++
        // +++++ end AI-generated +++++
        // ++++++++++++++++++++++++++++

    }

    public void RenderObjects(List<GameObject> obstacles, double playerX, GameState state)
    {
        /*
        Objects are spawned somewhere along the x axis (road width).
        They get scaled depending on how far along they are on the z axis (the "distance" to the player). 
        We sort the objects so we draw the furthest ones first (The Painter's Algorithm)
        */

        var r = (Renderer*)_renderer;
        int horizonY = ScreenHeight / 2 - 50;
        int vanishingPointX = ScreenWidth / 2;

        obstacles.Sort((a, b) => b.Z.CompareTo(a.Z));

        foreach (var obs in obstacles)
        {
            int y = horizonY + (int)(4000.0 / obs.Z);

            // Give trees and coins different base scales
            double baseScale = obs is Obstacle ? 10000.0 : 3000.0;

            // The final 3D size using the custom scale
            int size = (int)(baseScale / obs.Z);

            double t = (double)(y - horizonY) / (ScreenHeight - horizonY);
            int currentCenterX = vanishingPointX - (int)(playerX * t);
            int roadHalfWidth = (int)(GameLogic.RoadWidth * t);
            int screenX = currentCenterX + (int)(obs.LaneOffset * roadHalfWidth);

            Rectangle<int> destRect = new Rectangle<int>(
                screenX - (size / 2), // X
                y - size,             // Y
                size,                 // Width
                size                  // Height
            );


            if (obs is Collectible)
            {
                long currentTimeMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                int currentFrame = (int)((currentTimeMs / _coinConfig.FrameDurationMs) % _coinConfig.FrameCount);

                Rectangle<int> srcRect = new Rectangle<int>(
                    currentFrame * _coinConfig.FrameWidth,
                    0,
                    _coinConfig.FrameWidth,
                    _coinConfig.FrameHeight
                );

                _sdl.RenderCopy((Renderer*)_renderer, (Texture*)_coinTexture, ref srcRect, ref destRect);
            }
            else if (obs is Obstacle)
            {
                _sdl.RenderCopy((Renderer*)_renderer, (Texture*)_treeTexture, null, ref destRect);
            }
        }
    }

    private IntPtr UploadImageToGPU(Image<Rgba32> image)
    {
        var texture = _sdl.CreateTexture(
            (Renderer*)_renderer,
            (uint)Silk.NET.SDL.PixelFormatEnum.Rgba32,
            (int)TextureAccess.Static,
            image.Width,
            image.Height
        );

        byte[] pixelData = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixelData);

        fixed (byte* pData = pixelData)
        {
            _sdl.UpdateTexture(texture, null, pData, image.Width * 4);
        }

        _sdl.SetTextureBlendMode(texture, BlendMode.Blend);

        return (IntPtr)texture;
    }

    private IntPtr LoadTexture(string path)
    {
        using var image = Image.Load<Rgba32>(path);

        return UploadImageToGPU(image);
    }

    private IntPtr CreateUITexture(string text)
    {
        using var image = new Image<Rgba32>(800, 60);
        image.Mutate(x => x.DrawText(text, _uiFont, SixLabors.ImageSharp.Color.White, new SixLabors.ImageSharp.PointF(20, 15)));

        return UploadImageToGPU(image);
    }

    public void RenderUI(double speed, double distance, double highScore, GameState state)
    {
        string text = state == GameState.Playing
            ? $"SPEED: {speed:F0} KM/H   SCORE: {distance:F0}   \nHIGHSCORE: {highScore:F0}"
            : $"GAME OVER! SCORE: {distance:F0}   \nHIGHSCORE: {highScore:F0} - PRESS ENTER";

        IntPtr textTexture = CreateUITexture(text);

        Rectangle<int> rect = new Rectangle<int>(0, 0, 800, 60);
        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)textTexture, null, ref rect);

        _sdl.DestroyTexture((Texture*)textTexture);

        _sdl.RenderPresent((Renderer*)_renderer);
    }

    public void RenderPlayer(string state)
    {
        // Check state (steering left/right or going straight(center))
        int col = _bikeConfig.Animations[state];

        Rectangle<int> srcRect = new Rectangle<int>(
            col * _bikeConfig.FrameWidth, // Move X over by the frame width
            0,
            _bikeConfig.FrameWidth,
            _bikeConfig.FrameHeight
        );

        int x = (ScreenWidth / 2) - (_bikeConfig.FrameWidth / 2);
        int y = ScreenHeight - _bikeConfig.FrameHeight;
        Rectangle<int> destRect = new Rectangle<int>(x, y, _bikeConfig.FrameWidth, _bikeConfig.FrameHeight);

        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)_bikeTexture, ref srcRect, ref destRect);
    }

    public void RenderStartScreen(Difficulty currentDifficulty)
    {

        string easyPointer = currentDifficulty == Difficulty.Easy ? "> " : "  ";
        string medPointer = currentDifficulty == Difficulty.Medium ? "> " : "  ";
        string hardPointer = currentDifficulty == Difficulty.Hard ? "> " : "  ";

        string menuText =
            "        NEONRIDER\n\n\n" +
            "SELECT DIFFICULTY:\n" +
            $"{easyPointer}EASY\n" +
            $"{medPointer}MEDIUM\n" +
            $"{hardPointer}HARD\n\n\n" +
            "PRESS ENTER TO START\n\n"
           ;

        using var image = new Image<Rgba32>(600, 400);

        image.Mutate(x => x.DrawText(menuText, _uiFont, SixLabors.ImageSharp.Color.Cyan, new SixLabors.ImageSharp.PointF(20, 20)));

        var texture = _sdl.CreateTexture(
            (Renderer*)_renderer,
            (uint)Silk.NET.SDL.PixelFormatEnum.Abgr8888,
            (int)TextureAccess.Static,
            image.Width,
            image.Height
        );

        byte[] pixelData = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixelData);
        fixed (byte* pData = pixelData)
        {
            _sdl.UpdateTexture(texture, null, pData, image.Width * 4);
        }
        _sdl.SetTextureBlendMode(texture, BlendMode.Blend);

        int x = (ScreenWidth / 2) - (image.Width / 2) - 70;
        int y = (ScreenHeight / 2) - (image.Height / 2) - 40;
        Rectangle<int> destRect = new Rectangle<int>(x, y, image.Width, image.Height);

        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texture, null, ref destRect);

        _sdl.DestroyTexture((Texture*)texture);
    }

    public void RenderGameOverScreen(double score, double highScore)
    {
        var r = (Renderer*)_renderer;

        _sdl.SetRenderDrawColor(r, 200, 0, 0, 150); // Slightly darker red
        Rectangle<int> screenRect = new Rectangle<int>(0, 0, ScreenWidth, ScreenHeight);
        _sdl.RenderFillRect(r, ref screenRect);

        string gameOverText =
            "       CRASHED!\n\n" +
            $"   SCORE: {score:F0}\n" +
            $"   BEST:  {highScore:F0}\n\n" +
            "   PRESS ENTER TO RETRY";

        using var image = new Image<Rgba32>(600, 300);
        image.Mutate(x => x.DrawText(gameOverText, _uiFont, SixLabors.ImageSharp.Color.White, new SixLabors.ImageSharp.PointF(20, 20)));

        var texture = _sdl.CreateTexture(
            (Renderer*)_renderer,
            (uint)Silk.NET.SDL.PixelFormatEnum.Abgr8888,
            (int)TextureAccess.Static,
            image.Width,
            image.Height
        );

        byte[] pixelData = new byte[image.Width * image.Height * 4];
        image.CopyPixelDataTo(pixelData);
        fixed (byte* pData = pixelData)
        {
            _sdl.UpdateTexture(texture, null, pData, image.Width * 4);
        }
        _sdl.SetTextureBlendMode(texture, BlendMode.Blend);

        int x = (ScreenWidth / 2) - (image.Width / 2);
        int y = (ScreenHeight / 2) - (image.Height / 2);
        Rectangle<int> destRect = new Rectangle<int>(x, y, image.Width, image.Height);

        _sdl.RenderCopy((Renderer*)_renderer, (Texture*)texture, null, ref destRect);

        _sdl.DestroyTexture((Texture*)texture);
    }

    public void RenderPresent()
    {
        _sdl.RenderPresent((Renderer*)_renderer);
    }
}

