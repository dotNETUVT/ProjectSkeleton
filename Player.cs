// AI-generated
using System;
using Silk.NET.SDL;

namespace TheAdventure;

public class Player : IEntity
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; } = 32;
    public int Height { get; } = 32;
    public bool IsActive { get; set; } = true;

    public float Speed { get; set; } = 250f; // pixels per second
    public int Hp { get; set; } = 100;
    public int MaxHp { get; set; } = 100;

    public int Level { get; set; } = 1;
    public int Xp { get; set; } = 0;
    public int XpNeeded => Level * 10;

    public double ShootCooldown { get; set; } = 0.25; // seconds between shots
    private double _shootTimer = 0;

    public int Damage { get; set; } = 20;

    public Player(float startX, float startY)
    {
        X = startX;
        Y = startY;
    }

    public void Update(double deltaTime)
    {
        if (_shootTimer > 0)
        {
            _shootTimer -= deltaTime;
        }
    }

    public bool CanShoot()
    {
        if (_shootTimer <= 0)
        {
            _shootTimer = ShootCooldown;
            return true;
        }
        return false;
    }

    public void AddXp(int amount)
    {
        Xp += amount;
        if (Xp >= XpNeeded)
        {
            Xp -= XpNeeded;
            Level++;
            MaxHp += 15;
            Hp = MaxHp; // heal on level up
            ShootCooldown = Math.Max(0.08, ShootCooldown - 0.015);
            Damage += 5;
            Speed += 15f;
        }
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        int px = (int)X;
        int py = (int)Y;
        int halfW = Width / 2;
        int halfH = Height / 2;

        // Draw Player Wings / Body using Neon Cyan lines
        for (int i = 0; i < 3; i++)
        {
            byte alpha = (byte)(255 - i * 60);
            sdl.SetRenderDrawColor(renderer, 0, 255, 255, alpha); // Cyan neon glow

            // Draw a diamond shape
            sdl.RenderDrawLine(renderer, px, py - halfH - i, px + halfW + i, py);
            sdl.RenderDrawLine(renderer, px + halfW + i, py, px, py + halfH + i);
            sdl.RenderDrawLine(renderer, px, py + halfH + i, px - halfW - i, py);
            sdl.RenderDrawLine(renderer, px - halfW - i, py, px, py - halfH - i);
        }

        // Draw Player Cockpit Core (White rect)
        var coreRect = new Silk.NET.Maths.Rectangle<int>(px - 4, py - 4, 8, 8);
        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        sdl.RenderFillRect(renderer, &coreRect);
    }
}
// end AI-generated
