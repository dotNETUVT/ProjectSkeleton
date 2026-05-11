using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class BringerOfDeathBulletAnimationLoader
{
    private const string BulletPath = "Content/Bringer-of-Death_Cast/Spell";
    private const string FilePrefix = "Bringer-of-Death_Spell_";
    private const int FrameCount = 4;
    
    public static Animation LoadAnimation(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string fullPath = Path.Combine(basePath, BulletPath);
        
        if (!Directory.Exists(fullPath))
        {
            return new Animation();
        }
        
        Animation anim = new Animation();
        for (int i = 1; i <= FrameCount; i++)
        {
            string fileName = $"{FilePrefix}{i}.png";
            string filePath = Path.Combine(fullPath, fileName);
            if (File.Exists(filePath))
            {
                int texId = renderer.LoadTextureFromPath(filePath, out _);
                anim.FrameTextureIds.Add(texId);
            }
            else
            {
                anim.FrameTextureIds.Add(-1);
            }
        }
        anim.FrameDuration = 0.08f;
        return anim;
    }
}