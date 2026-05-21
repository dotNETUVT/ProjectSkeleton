using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public class RangedWeapon : IWeapon
{
    public void Attack(Player player, int targetX, int targetY, List<Projectile> projectiles, ref Rectangle<int>? meleeBox, ref int meleeTimer)
    {
        AudioManager.PlaySfx("assets/projectile.wav");
        projectiles.Add(new Projectile(player.X + player.Size / 2, player.Y + player.Size / 2, targetX, targetY));
    }
}