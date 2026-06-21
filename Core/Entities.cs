// AI-generated
using System;

namespace RogueGame.Core;

public abstract class GameEntity : IEntity
{
    public string Name { get; init; }
    public int X { get; set; }
    public int Y { get; set; }
    public abstract char Symbol { get; }
    public abstract ConsoleColor Color { get; }

    protected GameEntity(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;
    }
}

public class Player : GameEntity, IDamageable
{
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Score { get; set; }

    public override char Symbol => '@';
    public override ConsoleColor Color => ConsoleColor.Green;

    public Player(string name, int x, int y, int maxHealth) : base(name, x, y)
    {
        MaxHealth = maxHealth;
        Health = maxHealth;
        Score = 0;
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Clamp(Health - amount, 0, MaxHealth);
    }

    public void Heal(int amount)
    {
        Health = Math.Clamp(Health + amount, 0, MaxHealth);
    }

    public bool IsDead => Health <= 0;
}

public class Monster : GameEntity, IDamageable
{
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Damage { get; init; }
    
    private readonly char _symbol;
    private readonly ConsoleColor _color;

    public override char Symbol => _symbol;
    public override ConsoleColor Color => _color;

    public Monster(string name, int x, int y, char symbol, ConsoleColor color, int health, int damage) 
        : base(name, x, y)
    {
        _symbol = symbol;
        _color = color;
        MaxHealth = health;
        Health = health;
        Damage = damage;
    }

    public void TakeDamage(int amount)
    {
        Health = Math.Clamp(Health - amount, 0, MaxHealth);
    }

    public bool IsDead => Health <= 0;
}
// end AI-generated
