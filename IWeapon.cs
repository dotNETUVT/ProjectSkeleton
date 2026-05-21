using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public interface IWeapon
{
    void Attack(Player player, int targetX, int targetY, List<Projectile> projectiles, ref Rectangle<int>? meleeBox, ref int meleeTimer);
}