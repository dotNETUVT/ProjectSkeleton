using System;
using Silk.NET.SDL;

namespace TheAdventure;

public class XpShard : IEntity
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; } = 10;
    public int Height { get; } = 10;
    public bool IsActive { get; set; } = false;

    public int Value { get; set; } = 1;
    public float Speed { get; private set; } = 0f;
    private const float MaxSpeed = 400f;
    private const float MagnetDistance = 150f;

    public void Spawn(float x, float y, int value)
    {
        X = x;
        Y = y;
        Value = value;
        IsActive = true;
        Speed = 0f;
    }

    public void Update(double deltaTime)
    {
    }

    // AI-generated
    public void AttractTo(float px, float py, double deltaTime)
    {
        float dx = px - X;
        float dy = py - Y;
        float dist = (float)Math.Sqrt(dx * dx + dy * dy);

        if (dist < MagnetDistance)
        {
            Speed = Math.Min(MaxSpeed, Speed + 400f * (float)deltaTime);
            X += (dx / dist) * Speed * (float)deltaTime;
            Y += (dy / dist) * Speed * (float)deltaTime;
        }
    }
    // end AI-generated

    // AI-generated
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        if (!IsActive) return;

        int px = (int)X;
        int py = (int)Y;
        int size = Width / 2;

        sdl.SetRenderDrawColor(renderer, 50, 255, 50, 255); // Green Neon
        sdl.RenderDrawLine(renderer, px, py - size, px + size, py);
        sdl.RenderDrawLine(renderer, px + size, py, px, py + size);
        sdl.RenderDrawLine(renderer, px, py + size, px - size, py);
        sdl.RenderDrawLine(renderer, px - size, py, px, py - size);

        var r = new Silk.NET.Maths.Rectangle<int>(px - 1, py - 1, 2, 2);
        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        sdl.RenderFillRect(renderer, &r);
    }
    // end AI-generated
}
