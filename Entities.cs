namespace TheAdventure;

public interface IEntity
{
    RectD Bounds { get; }

    bool IsAlive { get; }

    int Layer { get; }

    void Update(double deltaSeconds);

    void Render(GamePainter painter);
}

public abstract class Entity : IEntity
{
    protected Entity(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double X { get; set; }

    public double Y { get; set; }

    public double Width { get; }

    public double Height { get; }

    public bool IsAlive { get; protected set; } = true;

    public virtual int Layer => 10;

    public RectD Bounds => new(X, Y, Width, Height);

    public virtual void Update(double deltaSeconds)
    {
    }

    public abstract void Render(GamePainter painter);

    public void Kill()
    {
        IsAlive = false;
    }
}

public sealed class Player : Entity
{
    private const double Speed = 430;

    public Player(double x, double y)
        : base(x, y, 48, 48)
    {
        Lives = 3;
    }

    public int Lives { get; private set; }

    public int BulletCount { get; private set; } = 1;

    public override int Layer => 30;

    public void Reset(double x, double y)
    {
        X = x;
        Y = y;
        Lives = 3;
        BulletCount = 1;
        IsAlive = true;
    }

    public void Move(double horizontalAxis, double deltaSeconds, int playfieldWidth)
    {
        X = Math.Clamp(X + horizontalAxis * Speed * deltaSeconds, 14, playfieldWidth - Width - 14);
    }

    public void LoseLife()
    {
        Lives--;
    }

    public void AddLife()
    {
        Lives = Math.Min(3, Lives + 1);
    }

    public void AddBulletUpgrade()
    {
        BulletCount++;
    }

    public override void Render(GamePainter painter)
    {
        painter.DrawPlayer(X, Y);
    }
}

public sealed class Enemy : Entity
{
    private int _health;

    public Enemy(double x, double y, int level)
        : base(x, y, 48, 38)
    {
        _health = level == 3 ? 2 : 1;
    }

    public override int Layer => 20;

    public PickupType? Drop { get; set; }

    public void TakeHit()
    {
        _health--;
        if (_health <= 0)
        {
            Kill();
        }
    }

    public override void Render(GamePainter painter)
    {
        painter.DrawChicken(X, Y, _health > 1);
    }
}

public sealed class Bullet : Entity
{
    private readonly double _horizontalSpeed;

    public Bullet(double x, double y, double horizontalSpeed = 0)
        : base(x, y, 8, 18)
    {
        _horizontalSpeed = horizontalSpeed;
    }

    public override int Layer => 15;

    public override void Update(double deltaSeconds)
    {
        X += _horizontalSpeed * deltaSeconds;
        Y -= 620 * deltaSeconds;
    }

    public override void Render(GamePainter painter)
    {
        painter.DrawBullet(X, Y);
    }
}

public sealed class Egg : Entity
{
    public Egg(double x, double y)
        : base(x, y, 10, 18)
    {
    }

    public override int Layer => 15;

    public override void Update(double deltaSeconds)
    {
        Y += 250 * deltaSeconds;
    }

    public override void Render(GamePainter painter)
    {
        painter.DrawEgg(X, Y);
    }
}

public sealed class PowerUp : Entity
{
    public PowerUp(double x, double y, PickupType type)
        : base(x, y, 24, 24)
    {
        Type = type;
    }

    public PickupType Type { get; }

    public override int Layer => 18;

    public override void Update(double deltaSeconds)
    {
        Y += 145 * deltaSeconds;
    }

    public override void Render(GamePainter painter)
    {
        painter.DrawPowerUp(X, Y, Type);
    }
}

public enum PickupType
{
    Life,
    SpreadShot
}

public readonly record struct RectD(double X, double Y, double Width, double Height)
{
    public bool Intersects(RectD other)
    {
        return X < other.X + other.Width &&
               X + Width > other.X &&
               Y < other.Y + other.Height &&
               Y + Height > other.Y;
    }
}
