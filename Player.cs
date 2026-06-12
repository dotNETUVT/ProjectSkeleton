using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public abstract class Player : IGameEntity
{
    protected const float Gravity = 1500f;
    protected const int GroundY = 700;

    public float X { get; }
    public float Y { get; protected set; }
    private float _velocityY;

    public bool IsOnGround => Y >= GroundY - Height;

    public abstract int Width { get; }
    public abstract int Height { get; }
    public abstract (byte R, byte G, byte B) Color { get; }
    protected abstract float JumpVelocity { get; }

    protected Player(float x)
    {
        X = x;
        // Y is set by each subclass constructor after Height is known
    }

    public void Jump()
    {
        if (IsOnGround)
            _velocityY = JumpVelocity;
    }

    public void Update(float deltaTime)
    {
        _velocityY += Gravity * deltaTime;
        Y += _velocityY * deltaTime;

        if (Y >= GroundY - Height)
        {
            Y = GroundY - Height;
            _velocityY = 0;
        }
    }

    public void Render(Sdl sdl, IntPtr renderer)
    {
        unsafe
        {
            var r = (Renderer*)renderer;
            sdl.SetRenderDrawColor(r, Color.R, Color.G, Color.B, 255);
            var body = new Rectangle<int>((int)X, (int)Y, Width, Height);
            sdl.RenderFillRect(r, ref body);
            RenderDetails(sdl, r);
        }
    }

    protected abstract unsafe void RenderDetails(Sdl sdl, Renderer* r);

    public Rectangle<int> Bounds => new((int)X, (int)Y, Width, Height);
}

public sealed class DinoPlayer : Player
{
    public DinoPlayer(float x) : base(x) { Y = GroundY - Height; }
    public override int Width => 40;
    public override int Height => 60;
    public override (byte R, byte G, byte B) Color => (50, 200, 80);
    protected override float JumpVelocity => -720f;

    protected override unsafe void RenderDetails(Sdl sdl, Renderer* r)
    {
        // Head bump
        sdl.SetRenderDrawColor(r, 80, 220, 100, 255);
        var head = new Rectangle<int>((int)X + 10, (int)Y - 20, 30, 25);
        sdl.RenderFillRect(r, ref head);
        // Eye dot
        sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
        var eye = new Rectangle<int>((int)X + 32, (int)Y - 14, 5, 5);
        sdl.RenderFillRect(r, ref eye);
    }
}

public sealed class CatPlayer : Player
{
    public CatPlayer(float x) : base(x) { Y = GroundY - Height; }
    public override int Width => 50;
    public override int Height => 40;
    public override (byte R, byte G, byte B) Color => (220, 140, 60);
    protected override float JumpVelocity => -650f;

    protected override unsafe void RenderDetails(Sdl sdl, Renderer* r)
    {
        // Cat ears
        sdl.SetRenderDrawColor(r, 240, 160, 80, 255);
        var earL = new Rectangle<int>((int)X + 5, (int)Y - 18, 12, 18);
        var earR = new Rectangle<int>((int)X + 33, (int)Y - 18, 12, 18);
        sdl.RenderFillRect(r, ref earL);
        sdl.RenderFillRect(r, ref earR);
        // Eye dots
        sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
        var eyeL = new Rectangle<int>((int)X + 12, (int)Y + 8, 5, 5);
        var eyeR = new Rectangle<int>((int)X + 33, (int)Y + 8, 5, 5);
        sdl.RenderFillRect(r, ref eyeL);
        sdl.RenderFillRect(r, ref eyeR);
    }
}
