// AI-generated
using System;
using Silk.NET.SDL;

namespace TheAdventure;

public class Particle : IEntity
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; } = 4;
    public int Height { get; } = 4;
    public bool IsActive { get; set; } = false;

    public float Vx { get; set; }
    public float Vy { get; set; }
    public double LifeTime { get; set; }
    public double MaxLifeTime { get; set; }

    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public void Spawn(float x, float y, float vx, float vy, double lifetime, byte r, byte g, byte b)
    {
        X = x;
        Y = y;
        Vx = vx;
        Vy = vy;
        LifeTime = lifetime;
        MaxLifeTime = lifetime;
        R = r;
        G = g;
        B = b;
        IsActive = true;
    }

    public void Update(double deltaTime)
    {
        if (!IsActive) return;

        X += Vx * (float)deltaTime;
        Y += Vy * (float)deltaTime;

        // Friction effect
        Vx *= (float)Math.Pow(0.1, deltaTime);
        Vy *= (float)Math.Pow(0.1, deltaTime);

        LifeTime -= deltaTime;
        if (LifeTime <= 0)
        {
            IsActive = false;
        }
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        if (!IsActive) return;

        double ratio = LifeTime / MaxLifeTime;
        byte alpha = (byte)(ratio * 255);

        sdl.SetRenderDrawColor(renderer, R, G, B, alpha);
        var r = new Silk.NET.Maths.Rectangle<int>((int)X - 2, (int)Y - 2, Width, Height);
        sdl.RenderFillRect(renderer, &r);
    }
}
// end AI-generated
