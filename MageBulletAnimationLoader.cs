using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class MageBulletAnimationLoader
{
    private const string BulletPath = "Content/Mage/Mage_bullet";
    private const string FilePrefix = "Mage_bullets";
    private const int TotalFrames = 4;
    
    public static Animation LoadAnimation(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string fullPath = Path.Combine(basePath, BulletPath);
        
        if (!Directory.Exists(fullPath))
        {
            return new Animation();
        }
        
        Animation anim = new Animation();
        for (int i = 0; i < TotalFrames; i++)
        {
            string fileName = $"{FilePrefix}{i}.png";
            string filePath = Path.Combine(fullPath, fileName);
            if (File.Exists(filePath))
                anim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                anim.FrameTextureIds.Add(-1);
        }
        anim.FrameDuration = 0.1f;
        return anim;
    }
}