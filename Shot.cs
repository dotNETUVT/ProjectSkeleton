namespace TheAdventure;

public sealed class Shot
{
    public Shot(Vec pos, Vec dir, double damage)
    {
        Pos = pos;
        Dir = dir.Normalized();
        Damage = damage;
    }

    public Vec Pos { get; private set; }

    public Vec Dir { get; }

    public double Damage { get; }

    public bool Dead { get; set; }

    public int Size => 7;

    private double Life { get; set; } = 1.8;

    public void Update(double dt)
    {
        Pos += Dir * 410 * dt;
        Life -= dt;
        if (Life <= 0)
        {
            Dead = true;
        }
    }
}
