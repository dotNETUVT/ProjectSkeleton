using Silk.NET.Maths;

namespace NutriQuest;

public class Enemy
{

    public Rectangle<int> Bounds => new Rectangle<int>((int)_exactX, (int)_exactY, _size, _size);
    private float _exactX;
    private float _exactY;
    private int _size;
    public float Speed { get; private set; }
    public bool IsFastMob { get; private set; }

    public Enemy(int x, int y, int size, float speed = 0.5f)
    {
        _exactX = x;
        _exactY = y;
        _size = size;
        Speed = speed;
        IsFastMob = speed >= 1.0f;
    }

    public void Update(Player player)
    {
        if (_exactX < player.X) _exactX += Speed;
        if (_exactX > player.X) _exactX -= Speed;
        if (_exactY < player.Y) _exactY += Speed;
        if (_exactY > player.Y) _exactY -= Speed;
    }
}