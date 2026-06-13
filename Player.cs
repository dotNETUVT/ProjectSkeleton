namespace TheAdventure;

public enum HeroKind
{
    Aragorn,
    Gandalf
}

public sealed class Player : IDamageable
{
    public Player(HeroKind kind, Vec pos)
    {
        Kind = kind;
        Pos = pos;

        if (kind == HeroKind.Aragorn)
        {
            Name = "Aragorn";
            MaxHp = 150;
            Hp = MaxHp;
            Speed = 215;
            Damage = 19;
            AttackRange = 66;
            Cooldown = 0.38;
            IsRanged = false;
        }
        else
        {
            Name = "Gandalf";
            MaxHp = 90;
            Hp = MaxHp;
            Speed = 185;
            Damage = 15;
            AttackRange = 500;
            Cooldown = 0.48;
            IsRanged = true;
        }
    }

    public string Name { get; }

    public HeroKind Kind { get; }

    public Vec Pos { get; private set; }

    public Vec Facing { get; private set; } = new(0, 1);

    public double MaxHp { get; private set; }

    public double Hp { get; private set; }

    public double Speed { get; private set; }

    public double Damage { get; private set; }

    public double AttackRange { get; private set; }

    public double Cooldown { get; private set; }

    public double AttackTimer { get; set; }

    public bool IsRanged { get; }

    public int Level { get; private set; } = 1;

    public int Xp { get; private set; }

    public int NextXp { get; private set; } = 5;

    public int Size => Kind == HeroKind.Aragorn ? 16 : 14;

    public bool IsDead => Hp <= 0;

    public void Move(Vec dir, double dt, int width, int height)
    {
        if (dir.Length() > 0)
        {
            var realDir = dir.Normalized();
            Facing = realDir;
            var move = realDir * Speed * dt;
            var nx = Math.Clamp(Pos.X + move.X, 20, width - 20);
            var ny = Math.Clamp(Pos.Y + move.Y, 50, height - 20);
            Pos = new Vec(nx, ny);
        }
    }

    public void TakeDamage(double amount)
    {
        Hp = Math.Max(0, Hp - amount);
    }

    public bool AddXp(int amount)
    {
        Xp += amount;
        if (Xp < NextXp)
        {
            return false;
        }

        Xp -= NextXp;
        Level++;
        NextXp += 3 + Level * 2;
        return true;
    }

    public string UpgradeDamage()
    {
        var bonus = Kind == HeroKind.Aragorn ? 5 : 4;
        Damage += bonus;
        return $"BONUS DAMAGE +{bonus}";
    }

    public string UpgradeHealth()
    {
        MaxHp += 25;
        Hp = Math.Min(MaxHp, Hp + 40);
        return "BONUS HEALTH +25";
    }

    public string UpgradeSpeed()
    {
        Speed += 18;
        Cooldown = Math.Max(0.16, Cooldown - 0.04);
        AttackRange += Kind == HeroKind.Gandalf ? 30 : 8;
        return "BONUS SPEED AND ATTACK RATE";
    }
}
