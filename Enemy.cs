using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

//Clasa de baza pentru inamici
public abstract class Enemy
{
    //hitbox = hitboxHalfSize * 2
    public const int HitboxHalfSize = 8;
    public const float AnimFrameSeconds = 0.15f;

    public float X;
    public float Y;
    public int Hp;
    public bool IsAlive = true;

    public readonly float Speed;
    // frame-uri de animatie
    private readonly Texture[] _frames;

    private float _animTimer;
    private int _currentFrame;

    protected Enemy(float x, float y, int hp, float speed, Texture[] frames)
    {
        X = x;
        Y = y;
        Hp = hp;
        Speed = speed;
        _frames = frames;
    }

    //Returneaza true daca un punct este in hitboxul inamicului (folosit pentru collision cu glontul)
    public bool ContainsPoint(float px, float py)
    {
        return px >= X - HitboxHalfSize && px <= X + HitboxHalfSize
            && py >= Y - HitboxHalfSize && py <= Y + HitboxHalfSize;
    }
    
    //folosit pentru enemy collision cu jucatorul
    public bool OverlapsBox(float cx, float cy, float halfSize)
    {
        return MathF.Abs(cx - X) <= HitboxHalfSize + halfSize
            && MathF.Abs(cy - Y) <= HitboxHalfSize + halfSize;
    }

    public void TakeDamage(int amount)
    {
        Hp -= amount;
        if (Hp <= 0) IsAlive = false;
    }

    //Metoda scrisa de GenAI
    // Drives animation timer + delegates movement to the subclass.
    public void Update(float dt, Player player)
    {
        _animTimer += dt;
        if (_animTimer >= AnimFrameSeconds)
        {
            _animTimer = 0;
            _currentFrame = (_currentFrame + 1) % _frames.Length;
        }

        UpdateMovement(dt, player);
    }

    // fiecare inamic da override pentru definire movement-ului
    protected abstract void UpdateMovement(float dt, Player player);

    public unsafe void Draw(Sdl sdl, Renderer* renderer)
    {
        var tex = _frames[_currentFrame];
        var dst = new Rectangle<int>((int)X - 12, (int)Y - 12, 24, 24);
        sdl.RenderCopy(renderer, tex.Handle, (Rectangle<int>*)null, &dst);
    }
}
