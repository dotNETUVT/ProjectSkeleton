namespace TheAdventure.Game.Entities;

public abstract class Enemy : IEntity
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public abstract int Width { get; }
    public abstract int Height { get; }
    public bool IsExpired => Hp <= 0 || IsOffScreen;
    public int Hp { get; protected set; }
    public bool IsDead => Hp <= 0;
    protected abstract bool IsOffScreen { get; }

    public abstract void Update(float deltaSeconds);

    public void TakeHit() => Hp = Math.Max(0, Hp - 1);

    public bool Intersects(float ox, float oy, int ow, int oh) =>
        X < ox + ow && X + Width > ox && Y < oy + oh && Y + Height > oy;
}
