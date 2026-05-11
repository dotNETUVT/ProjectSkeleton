using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class BulletAnimationLoader
{
    private const string DefaultAnimationPath = "Content/Bullet_Animation/Simple_Rifel";
    private const string FilePrefix = "simple_bullet";
    private const int TotalFrames = 4;
    
    public static Animation LoadAnimation(GameRenderer renderer, string? customFolderPath = null)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string folderPath = customFolderPath ?? DefaultAnimationPath;
        string fullPath = Path.Combine(basePath, folderPath);
        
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
            {
                int texId = renderer.LoadTextureFromPath(filePath, out _);
                anim.FrameTextureIds.Add(texId);
            }
            else
            {
                anim.FrameTextureIds.Add(-1);
            }
        }
        
        anim.FrameDuration = 0.1f;
        return anim;
    }
}