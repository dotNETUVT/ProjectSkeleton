using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class PlayerAnimationLoader
{
    private const string AnimationPath = "Content/Player_Animation";
    private const string FilePrefix = "player_run";
    private const int TotalFrames = 64;       
    private const int FramesPerDirection = 8;
    
    public static (Animation right, Animation rightDown, Animation down, Animation leftDown, 
                   Animation left, Animation leftUp, Animation up, Animation rightUp) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string fullPath = Path.Combine(basePath, AnimationPath);
        
        if (!Directory.Exists(fullPath))
        {
            return (new Animation(), new Animation(), new Animation(), new Animation(),
                    new Animation(), new Animation(), new Animation(), new Animation());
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
        
        Animation right     = new Animation();
        Animation rightDown = new Animation();
        Animation down      = new Animation();
        Animation leftDown  = new Animation();
        Animation left      = new Animation();
        Animation leftUp    = new Animation();
        Animation up        = new Animation();
        Animation rightUp   = new Animation();
        
        for (int i = 0; i < FramesPerDirection; i++) right    .FrameTextureIds.Add(allFrames[i]);
        for (int i = 8; i < 16; i++) rightDown.FrameTextureIds.Add(allFrames[i]);
        for (int i = 16; i < 24; i++) down     .FrameTextureIds.Add(allFrames[i]);
        for (int i = 24; i < 32; i++) leftDown .FrameTextureIds.Add(allFrames[i]);
        for (int i = 32; i < 40; i++) left     .FrameTextureIds.Add(allFrames[i]);
        for (int i = 40; i < 48; i++) leftUp   .FrameTextureIds.Add(allFrames[i]);
        for (int i = 48; i < 56; i++) up       .FrameTextureIds.Add(allFrames[i]);
        for (int i = 56; i < 64; i++) rightUp  .FrameTextureIds.Add(allFrames[i]);
        
        float frameDuration = 0.1f; 
        right    .FrameDuration = frameDuration;
        rightDown.FrameDuration = frameDuration;
        down     .FrameDuration = frameDuration;
        leftDown .FrameDuration = frameDuration;
        left     .FrameDuration = frameDuration;
        leftUp   .FrameDuration = frameDuration;
        up       .FrameDuration = frameDuration;
        rightUp  .FrameDuration = frameDuration;
        
        return (right, rightDown, down, leftDown, left, leftUp, up, rightUp);
    }
}