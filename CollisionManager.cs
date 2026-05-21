using System;
using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public static class CollisionManager
{
    public static int HandleProjectiles(List<Projectile> projectiles, List<Enemy> badFoods, Boss? finalBoss, out bool bossDefeated)
    {
        int scoreGained = 0;
        bossDefeated = false;

        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            projectiles[i].Update();
            
            if (projectiles[i].X < 0 || projectiles[i].X > GameSettings.ScreenWidth || 
                projectiles[i].Y < 0 || projectiles[i].Y > GameSettings.ScreenHeight)
            {
                projectiles.RemoveAt(i);
                continue;
            }

            bool hitSomething = false;

            if (finalBoss != null && !finalBoss.IsDefeated)
            {
                if (Physics.CheckCollision(projectiles[i].GetBounds(), finalBoss.Bounds))
                {
                    finalBoss.TakeDamage(15); // Modify to end faster
                    hitSomething = true;
                    Console.WriteLine($"Boss hit! HP: {finalBoss.CurrentHp}");
                    
                    if (finalBoss.IsDefeated)
                    {
                        bossDefeated = true;
                        projectiles.RemoveAt(i);
                        return scoreGained;
                    }
                }
            }

            if (!hitSomething)
            {
                for (int j = badFoods.Count - 1; j >= 0; j--)
                {
                    if (Physics.CheckCollision(projectiles[i].GetBounds(), badFoods[j].Bounds))
                    {
                        badFoods.RemoveAt(j);
                        hitSomething = true;
                        scoreGained += 10; // Modify to end faster
                        break;
                    }
                }
            }

            if (hitSomething)
            {
                projectiles.RemoveAt(i);
            }
        }

        return scoreGained;
    }

    public static int HandleInstantMelee(Rectangle<int> meleeBox, List<Enemy> badFoods, Boss? finalBoss, out bool bossDefeated)
    {
        int scoreGained = 0;
        bossDefeated = false;

        for (int j = badFoods.Count - 1; j >= 0; j--)
        {
            if (Physics.CheckCollision(meleeBox, badFoods[j].Bounds))
            {
                badFoods.RemoveAt(j);
                scoreGained += 10;
                Console.WriteLine($"SMASH! Junk food destroyed. Score: {scoreGained}");
            }
        }

        if (finalBoss != null && !finalBoss.IsDefeated && Physics.CheckCollision(meleeBox, finalBoss.Bounds))
        {
            finalBoss.TakeDamage(15);
            Console.WriteLine($"Boss SMASHED! HP: {finalBoss.CurrentHp}");
            if (finalBoss.IsDefeated)
            {
                bossDefeated = true;
            }
        }
        return scoreGained;
    }

    public static int HandlePlayerCollisions(Player player, List<Collectible> goodFoods, List<Enemy> badFoods, Boss? finalBoss, out bool playerDied)
    {
        int scoreGained = 0;
        playerDied = false;
        Rectangle<int> playerRect = player.GetBounds();

        // Good Food Collisions
        for (int i = goodFoods.Count - 1; i >= 0; i--)
        {
            if (Physics.CheckCollision(playerRect, goodFoods[i].Bounds))
            {
                goodFoods.RemoveAt(i);
                scoreGained += 5;
                Console.WriteLine("Yum! Gained energy.");
            }
        }

        // Bad Food Player Collisions
        foreach (var badFood in badFoods)
        {
            if (Physics.CheckCollision(playerRect, badFood.Bounds))
            {
                Console.WriteLine("GAME OVER! You were defeated by Junk Food.");
                playerDied = true;
                return scoreGained;
            }
        }

        // Boss Crush Logic
        if (finalBoss != null && !finalBoss.IsDefeated)
        {
            if (Physics.CheckCollision(playerRect, finalBoss.Bounds))
            {
                Console.WriteLine("GAME OVER! The Boss crushed you.");
                playerDied = true;
                return scoreGained;
            }
        }

        return scoreGained;
    }
}