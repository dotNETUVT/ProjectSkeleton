using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class BringerOfDeathAnimationLoader
{
    private const string WalkPath = "Content/Bringer-of-Death_Cast/Walk";
    private const string CastPath = "Content/Bringer-of-Death_Cast/Cast";
    private const string WalkPrefix = "Bringer-of-Death_Walk_";
    private const string CastPrefix = "Bringer-of-Death_Cast_";
    private const int WalkFrames = 8;
    private const int CastFrames = 9;
    
    public static (Animation walk, Animation cast) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string walkFullPath = Path.Combine(basePath, WalkPath);
        string castFullPath = Path.Combine(basePath, CastPath);
        
        if (!Directory.Exists(walkFullPath) || !Directory.Exists(castFullPath))
        {
            return (new Animation(), new Animation());
        }
        
        Animation walkAnim = new Animation();
        for (int i = 1; i <= WalkFrames; i++)
        {
            string fileName = $"{WalkPrefix}{i}.png";
            string filePath = Path.Combine(walkFullPath, fileName);
            if (File.Exists(filePath))
                walkAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                walkAnim.FrameTextureIds.Add(-1);
        }
        
        Animation castAnim = new Animation();
        for (int i = 1; i <= CastFrames; i++)
        {
            string fileName = $"{CastPrefix}{i}.png";
            string filePath = Path.Combine(castFullPath, fileName);
            if (File.Exists(filePath))
                castAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                castAnim.FrameTextureIds.Add(-1);
        }
        
        walkAnim.FrameDuration = 0.20f;
        castAnim.FrameDuration = 0.40f;
        
        return (walkAnim, castAnim);
    }
}