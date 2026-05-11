using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class MageAnimationLoader
{
    private const string RunPath = "Content/Mage/Mage_run";
    private const string AttackPath = "Content/Mage/Mage_attack";
    private const string RunPrefix = "Mage_run";
    private const string AttackPrefix = "Mage_attack";
    private const int FramesCount = 8;
    
    public static (Animation run, Animation attack) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string runFullPath = Path.Combine(basePath, RunPath);
        string attackFullPath = Path.Combine(basePath, AttackPath);
        
        if (!Directory.Exists(runFullPath) || !Directory.Exists(attackFullPath))
        {
            return (new Animation(), new Animation());
        }
        
        Animation runAnim = new Animation();
        for (int i = 0; i < FramesCount; i++)
        {
            string fileName = $"{RunPrefix}{i}.png";
            string filePath = Path.Combine(runFullPath, fileName);
            if (File.Exists(filePath))
                runAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                runAnim.FrameTextureIds.Add(-1);
        }
        
        Animation attackAnim = new Animation();
        for (int i = 0; i < FramesCount; i++)
        {
            string fileName = $"{AttackPrefix}{i}.png";
            string filePath = Path.Combine(attackFullPath, fileName);
            if (File.Exists(filePath))
                attackAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                attackAnim.FrameTextureIds.Add(-1);
        }
        
        runAnim.FrameDuration = 0.20f;
        attackAnim.FrameDuration = 0.20f; 
        return (runAnim, attackAnim);
    }
}