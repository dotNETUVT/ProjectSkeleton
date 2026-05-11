using System;
using System.IO;
using System.Collections.Generic;

namespace TheAdventure;

public static class NecromancerAnimationLoader
{
    private const string WalkPath = "Content/Necromancer/Necromancer_Walk";
    private const string SummonPath = "Content/Necromancer/Necromancer_Summon";
    private const string AttackPath = "Content/Necromancer/Necromancer_Attack";
    private const string WalkPrefix = "Necromancer_walk";
    private const string SummonPrefix = "Necromancer_Summon";
    private const string AttackPrefix = "Necromancer_Attack";
    private const int WalkFrames = 8;
    private const int SummonFrames = 10;
    private const int AttackFrames = 13;
    
    public static (Animation walk, Animation summon, Animation attack) LoadAnimations(GameRenderer renderer)
    {
        string basePath = AppDomain.CurrentDomain.BaseDirectory;
        string walkFullPath = Path.Combine(basePath, WalkPath);
        string summonFullPath = Path.Combine(basePath, SummonPath);
        string attackFullPath = Path.Combine(basePath, AttackPath);
        
        if (!Directory.Exists(walkFullPath) || !Directory.Exists(summonFullPath) || !Directory.Exists(attackFullPath))
        {
            return (new Animation(), new Animation(), new Animation());
        }
        
        Animation walkAnim = new Animation();
        for (int i = 0; i < WalkFrames; i++)
        {
            string fileName = $"{WalkPrefix}{i}.png";
            string filePath = Path.Combine(walkFullPath, fileName);
            if (File.Exists(filePath))
                walkAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                walkAnim.FrameTextureIds.Add(-1);
        }
        
        Animation summonAnim = new Animation();
        for (int i = 0; i < SummonFrames; i++)
        {
            string fileName = $"{SummonPrefix}{i}.png";
            string filePath = Path.Combine(summonFullPath, fileName);
            if (File.Exists(filePath))
                summonAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                summonAnim.FrameTextureIds.Add(-1);
        }
        
        Animation attackAnim = new Animation();
        for (int i = 0; i < AttackFrames; i++)
        {
            string fileName = $"{AttackPrefix}{i}.png";
            string filePath = Path.Combine(attackFullPath, fileName);
            if (File.Exists(filePath))
                attackAnim.FrameTextureIds.Add(renderer.LoadTextureFromPath(filePath, out _));
            else
                attackAnim.FrameTextureIds.Add(-1);
        }
        
        walkAnim.FrameDuration = 0.20f;
        summonAnim.FrameDuration = 0.20f;
        attackAnim.FrameDuration = 0.20f;
        return (walkAnim, summonAnim, attackAnim);
    }
}