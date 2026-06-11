using System;
using Silk.NET.SDL;

namespace TheAdventure;

public class Bullet : IEntity
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; } = 8;
    public int Height { get; } = 8;
    public bool IsActive { get; set; } = false;

    public float Vx { get; set; }
    public float Vy { get; set; }
    public float Speed { get; } = 600f;
    public int Damage { get; set; } = 20;

    public void Launch(float startX, float startY, float targetX, float targetY, int damage)
    {
        X = startX;
        Y = startY;
        Damage = damage;
        IsActive = true;

        float dx = targetX - startX;
        float dy = targetY - startY;
        float distance = (float)Math.Sqrt(dx * dx + dy * dy);

        if (distance > 0)
        {
            Vx = (dx / distance) * Speed;
            Vy = (dy / distance) * Speed;
        }
        else
        {
            Vx = Speed;
            Vy = 0;
        }
    }

    public void Update(double deltaTime)
    {
        if (!IsActive) return;

        X += Vx * (float)deltaTime;
        Y += Vy * (float)deltaTime;

        // Offscreen check (assuming 800x800 arena, with some margin)
        if (X < -50 || X > 850 || Y < -50 || Y > 850)
        {
            IsActive = false;
        }
    }

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        if (!IsActive) return;

        int px = (int)X;
        int py = (int)Y;

        // Draw a neon yellow/orange line along its movement path to look like a laser trail
        sdl.SetRenderDrawColor(renderer, 255, 200, 0, 255); // Neon Orange/Yellow
        
        // Calculate a trailing line based on velocity
        float length = 12f;
        float speedVal = (float)Math.Sqrt(Vx * Vx + Vy * Vy);
        float lx = speedVal > 0 ? (Vx / speedVal) * length : 0;
        float ly = speedVal > 0 ? (Vy / speedVal) * length : 0;

        sdl.RenderDrawLine(renderer, px, py, (int)(px - lx), (int)(py - ly));
        
        var head = new Silk.NET.Maths.Rectangle<int>(px - 2, py - 2, 4, 4);
        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        sdl.RenderFillRect(renderer, &head);
    }
    // end AI-generated
}

