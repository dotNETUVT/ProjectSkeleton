namespace TheAdventure;

public abstract class Enemy : IDamageable
{
    protected Enemy(Vec pos, double hp, double speed, double damage, int xp, int size)
    {
        Pos = pos;
        MaxHp = hp;
        Hp = hp;
        Speed = speed;
        Damage = damage;
        XpValue = xp;
        Size = size;
    }

    public Vec Pos { get; private set; }

    public double MaxHp { get; }

    public double Hp { get; private set; }

    public double Speed { get; }

    public double Damage { get; }

    public int XpValue { get; }

    public int Size { get; }

    public bool IsDead => Hp <= 0;

    public abstract int Score { get; }

    public abstract string Name { get; }

    public void Update(Vec target, double dt)
    {
        var dir = (target - Pos).Normalized();
        Pos += dir * Speed * dt;
    }

    public void TakeDamage(double amount)
    {
        Hp = Math.Max(0, Hp - amount);
    }
}

public sealed class Orc : Enemy
{
    public Orc(Vec pos) : base(pos, 25, 86, 8, 1, 12)
    {
    }

    public override int Score => 20;

    public override string Name => "ORC";
}

public sealed class UrukHai : Enemy
{
    public UrukHai(Vec pos) : base(pos, 48, 72, 13, 2, 15)
    {
    }

    public override int Score => 45;

    public override string Name => "URUK";
}

public sealed class Troll : Enemy
{
    public Troll(Vec pos) : base(pos, 120, 45, 24, 5, 24)
    {
    }

    public override int Score => 120;

    public override string Name => "TROLL";
}
