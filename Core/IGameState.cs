using System;

namespace RogueGame.Core;

public enum TileType
{
    Wall,
    Floor,
    Exit
}

public interface IEntity
{
    string Name { get; }
    int X { get; set; }
    int Y { get; set; }
    char Symbol { get; }
    ConsoleColor Color { get; }
}

public interface IDamageable
{
    int Health { get; }
    int MaxHealth { get; }
    void TakeDamage(int amount);
    bool IsDead => Health <= 0;
}
