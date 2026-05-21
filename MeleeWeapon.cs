using System;
using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public class MeleeWeapon : IWeapon
{
    public void Attack(Player player, int targetX, int targetY, List<Projectile> projectiles, ref Rectangle<int>? meleeBox, ref int meleeTimer)
    {
        if (meleeTimer > 0) return;

        AudioManager.PlaySfx("assets/Sword.wav");
        
        int centerX = player.X + player.Size / 2;
        int centerY = player.Y + player.Size / 2;
        
        float dx = targetX - centerX;
        float dy = targetY - centerY;
        float length = (float)Math.Sqrt(dx * dx + dy * dy);
        
        int reach = 80;
        int meleeSize = 120;
        
        int boxX = centerX + (int)((dx / length) * reach) - meleeSize / 2;
        int boxY = centerY + (int)((dy / length) * reach) - meleeSize / 2;
        
        meleeBox = new Rectangle<int>(boxX, boxY, meleeSize, meleeSize);
        meleeTimer = 15;
    }
}