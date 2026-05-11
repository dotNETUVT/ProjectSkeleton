using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class ZombieAnimationLoader
{
    private const string AnimationPath = "Content/Zombie_Animation";
    private const string FilePrefix = "zombie_run";
    private const int FramesPerDirection = 8;
    
    public static (Animation down, Animation up, Animation left, Animation right) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string fullPath = Path.Combine(basePath, AnimationPath);
        
        if (!Directory.Exists(fullPath))
        {
            return (new Animation(), new Animation(), new Animation(), new Animation());
        }
        
        List<int> allFrames = new List<int>();
        for (int i = 0; i < 32; i++)
        {
            string fileName = $"{FilePrefix}{i}.png";
            string filePath = Path.Combine(fullPath, fileName);
            
            if (File.Exists(filePath))
            {
                int texId = renderer.LoadTextureFromPath(filePath, out _);
                allFrames.Add(texId);
            }
            else
            {
                allFrames.Add(-1);
            }
        }
        
        Animation down  = new Animation();
        Animation right = new Animation();
        Animation up    = new Animation();
        Animation left  = new Animation();
        
        for (int i = 0; i < 8; i++)  if (allFrames[i]   != -1) down.FrameTextureIds.Add(allFrames[i]);
        for (int i = 8; i < 16; i++) if (allFrames[i]   != -1) right.FrameTextureIds.Add(allFrames[i]);
        for (int i = 16; i < 24; i++) if (allFrames[i]  != -1) up.FrameTextureIds.Add(allFrames[i]);
        for (int i = 24; i < 32; i++) if (allFrames[i]  != -1) left.FrameTextureIds.Add(allFrames[i]);
        
        down.FrameDuration = right.FrameDuration = up.FrameDuration = left.FrameDuration = 0.1f;
        
        return (down, up, left, right);
    }
}