namespace TheAdventure;

public sealed class Weapon
{
    public Weapon(string name, double damage)
    {
        Name = name;
        Damage = damage;
    }

    public string Name { get; }

    public double Damage { get; private set; }

    public void Upgrade(double amount)
    {
        Damage += amount;
    }
}
