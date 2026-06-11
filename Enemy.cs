using System;
using Silk.NET.SDL;

namespace TheAdventure;

public abstract class Enemy : IEntity
{
    public float X { get; set; }
    public float Y { get; set; }
    public abstract int Width { get; }
    public abstract int Height { get; }
    public bool IsActive { get; set; } = true;

    public int Hp { get; protected set; }
    public int MaxHp { get; protected set; }
    public float Speed { get; protected set; }
    public int Damage { get; protected set; }
    public int XpValue { get; protected set; }

    public abstract byte R { get; }
    public abstract byte G { get; }
    public abstract byte B { get; }

    protected Enemy(float startX, float startY)
    {
        X = startX;
        Y = startY;
    }

    public virtual void Update(double deltaTime)
    {
    }

    public void MoveTowards(float targetX, float targetY, double deltaTime)
    {
        float dx = targetX - X;
        float dy = targetY - Y;
        float distance = (float)Math.Sqrt(dx * dx + dy * dy);

        if (distance > 1.0f)
        {
            X += (dx / distance) * Speed * (float)deltaTime;
            Y += (dy / distance) * Speed * (float)deltaTime;
        }
    }

    public void TakeDamage(int amt)
    {
        Hp -= amt;
        if (Hp <= 0)
        {
            Hp = 0;
            IsActive = false;
        }
    }

    public abstract unsafe void Render(Sdl sdl, Renderer* renderer);
}

public class TriangleEnemy : Enemy
{
    public override int Width => 24;
    public override int Height => 24;
    public override byte R => 255;
    public override byte G => 50;
    public override byte B => 50; // Red

    public TriangleEnemy(float x, float y) : base(x, y)
    {
        MaxHp = 20;
        Hp = MaxHp;
        Speed = 100f;
        Damage = 10;
        XpValue = 1;
    }

    // AI-generated
    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        int px = (int)X;
        int py = (int)Y;
        int hw = Width / 2;
        int hh = Height / 2;

        // Render Red Triangle Glow
        for (int i = 0; i < 2; i++)
        {
            byte alpha = (byte)(255 - i * 100);
            sdl.SetRenderDrawColor(renderer, R, G, B, alpha);
            sdl.RenderDrawLine(renderer, px, py - hh - i, px + hw + i, py + hh + i);
            sdl.RenderDrawLine(renderer, px + hw + i, py + hh + i, px - hw - i, py + hh + i);
            sdl.RenderDrawLine(renderer, px - hw - i, py + hh + i, px, py - hh - i);
        }
    }
    // end AI-generated

}

public class SquareEnemy : Enemy
{
    public override int Width => 28;
    public override int Height => 28;
    public override byte R => 255;
    public override byte G => 150;
    public override byte B => 0; // Orange

    public SquareEnemy(float x, float y) : base(x, y)
    {
        MaxHp = 50;
        Hp = MaxHp;
        Speed = 70f; // Slower but tankier
        Damage = 15;
        XpValue = 3;
    }

    // AI-generated
    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        int px = (int)X;
        int py = (int)Y;
        int hw = Width / 2;
        int hh = Height / 2;

        for (int i = 0; i < 2; i++)
        {
            byte alpha = (byte)(255 - i * 100);
            sdl.SetRenderDrawColor(renderer, R, G, B, alpha);
            var r = new Silk.NET.Maths.Rectangle<int>(px - hw - i, py - hh - i, Width + i * 2, Height + i * 2);
            sdl.RenderDrawRect(renderer, &r);
        }
    }
    // end AI-generated
}

public class PentagramEnemy : Enemy
{
    public override int Width => 20;
    public override int Height => 20;
    public override byte R => 200;
    public override byte G => 50;
    public override byte B => 255; // Purple

    public PentagramEnemy(float x, float y) : base(x, y)
    {
        MaxHp = 15;
        Hp = MaxHp;
        Speed = 160f; // Fast and fragile
        Damage = 8;
        XpValue = 2;
    }

    // AI-generated
    public override unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        int px = (int)X;
        int py = (int)Y;
        int hw = Width / 2;
        int hh = Height / 2;

        // Render Diamond shape
        for (int i = 0; i < 2; i++)
        {
            byte alpha = (byte)(255 - i * 100);
            sdl.SetRenderDrawColor(renderer, R, G, B, alpha);
            sdl.RenderDrawLine(renderer, px, py - hh - i, px + hw + i, py);
            sdl.RenderDrawLine(renderer, px + hw + i, py, px, py + hh + i);
            sdl.RenderDrawLine(renderer, px, py + hh + i, px - hw - i, py);
            sdl.RenderDrawLine(renderer, px - hw - i, py, px, py - hh - i);
        }
    }
    // end AI-generated
}
