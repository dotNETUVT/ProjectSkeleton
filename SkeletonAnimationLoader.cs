using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class SkeletonAnimationLoader
{
    private const string AnimationPath = "Content/Normal_Skelet";
    private const string FilePrefix = "normal_skeleton";
    private const int TotalFrames = 40;
    private const int FramesPerDirection = 10;
    
    public static (Animation down, Animation up, Animation left, Animation right) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string fullPath = Path.Combine(basePath, AnimationPath);
        
        if (!Directory.Exists(fullPath))
        {
            return (new Animation(), new Animation(), new Animation(), new Animation());
        }
        
        List<int> allFrames = new List<int>();
        for (int i = 0; i < TotalFrames; i++)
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
        Animation up    = new Animation();
        Animation left  = new Animation();
        Animation right = new Animation();
        
        for (int i = 0; i < FramesPerDirection; i++)   down .FrameTextureIds.Add(allFrames[i]);     
        for (int i = 10; i < 20; i++)                  up   .FrameTextureIds.Add(allFrames[i]); 
        for (int i = 20; i < 30; i++)                  left .FrameTextureIds.Add(allFrames[i]); 
        for (int i = 30; i < 40; i++)                  right.FrameTextureIds.Add(allFrames[i]); 
        
        float frameDuration = 0.1f;
        down.FrameDuration = up.FrameDuration = left.FrameDuration = right.FrameDuration = frameDuration;
        return (down, up, left, right);
    }
}