using System.Drawing;

namespace TheAdventure;

public class BringerOfDeathBullet : GameObject
{
    public float X, Y;
    public float Vx, Vy;
    private float _worldWidth, _worldHeight;
    private Animation _animation;
    private float _rotationAngle;
    
    public BringerOfDeathBullet(float x, float y, float dx, float dy, float worldWidth, float worldHeight, Animation animation)
    {
        X = x;
        Y = y;
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        float spd = 350f;
        Vx = dx * spd;
        Vy = dy * spd;
        _rotationAngle = (float)Math.Atan2(dy, dx);
        _animation = animation;
    }
    
    public void Update(float dt)
    {
        X += Vx * dt;
        Y += Vy * dt;
        _animation?.Update(dt);
        
        if (X < -200 || X > _worldWidth + 200 || Y < -200 || Y > _worldHeight + 200)
            IsAlive = false;
    }
    
    public int GetCurrentTextureId() => _animation?.GetCurrentFrame() ?? -1;
    public float GetRotation() => _rotationAngle;
    public Rectangle GetBounds() => new Rectangle((int)X, (int)Y, 40, 25);
}