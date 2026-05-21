using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public class Boss : Enemy 
{
    public int MaxHp { get; private set; } = 500;
    public int CurrentHp { get; private set; }
    public bool IsDefeated => CurrentHp <= 0;
    private int _spawnTimer = 0;
    private int _soundTimer = 0;

    public Boss(int startX, int startY) : base(startX, startY, 150, 0.2f)
    {
        CurrentHp = MaxHp;
    }

    public void TakeDamage(int damage)
    {
        CurrentHp -= damage;
        if (CurrentHp < 0) CurrentHp = 0;
    }

    public void Update(Player player, List<Enemy> badFoods) 
    {
        if (IsDefeated) return;

        base.Update(player);

        // Boss attack
        _spawnTimer++;
        if (_spawnTimer > 90)
        {
            badFoods.Add(new Enemy(Bounds.Origin.X + Bounds.Size.X / 2, Bounds.Origin.Y + Bounds.Size.Y / 2, 50, 1.2f));
            _spawnTimer = 0;
        }

        _soundTimer++;  
        if (_soundTimer >= 600)
        {
            AudioManager.PlaySfx("assets/Boss.wav");
            _soundTimer = 0;
        }
    }
}