using System.Drawing;

namespace TheAdventure;

public class Bullet : GameObject
{
    public float X, Y;
    public float Vx, Vy;
    private float _worldWidth, _worldHeight;
    
    private Animation _animation = null!;
    private float _rotationAngle;
    
    private Enemy? _target;
    private const float TurnSpeed = 720f;
    
    public int PierceHits { get; set; } = 0;
    
    public Bullet(float x, float y, float angle, float worldWidth, float worldHeight, Animation animation, Enemy? target = null)
    {
        X = x;
        Y = y;
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        float spd = 600f;
        Vx = (float)Math.Cos(angle) * spd;
        Vy = (float)Math.Sin(angle) * spd;
        _rotationAngle = angle;
        _animation = animation;
        _target = target;
    }
    
    public void Update(float dt)
    {
        if (_target != null && _target.IsAlive)
        {
            float targetCenterX = _target.X + _target.Width / 2;
            float targetCenterY = _target.Y + _target.Height / 2;
            float dx = targetCenterX - X;
            float dy = targetCenterY - Y;
            float distToTarget = (float)Math.Sqrt(dx * dx + dy * dy);
            if (distToTarget > 0.01f)
            {
                float desiredX = dx / distToTarget;
                float desiredY = dy / distToTarget;
                float currentSpeed = (float)Math.Sqrt(Vx * Vx + Vy * Vy);
                if (currentSpeed > 0.01f)
                {
                    float currentDirX = Vx / currentSpeed;
                    float currentDirY = Vy / currentSpeed;
                    float dot = currentDirX * desiredX + currentDirY * desiredY;
                    dot = Math.Clamp(dot, -1f, 1f);
                    float angleBetween = (float)Math.Acos(dot);
                    float maxTurn = TurnSpeed * (float)Math.PI / 180f * dt;
                    float turnAngle = Math.Min(angleBetween, maxTurn);
                    float perp = currentDirX * desiredY - currentDirY * desiredX;
                    float sign = Math.Sign(perp);
                    float newAngle = (float)Math.Atan2(currentDirY, currentDirX) + sign * turnAngle;
                    float newDirX = (float)Math.Cos(newAngle);
                    float newDirY = (float)Math.Sin(newAngle);
                    Vx = newDirX * currentSpeed;
                    Vy = newDirY * currentSpeed;
                    _rotationAngle = newAngle;
                }
            }
        }
        
        X += Vx * dt;
        Y += Vy * dt;
        
        if (X < -100 || X > _worldWidth + 100 || Y < -100 || Y > _worldHeight + 100)
            IsAlive = false;
        
        _animation?.Update(dt);
    }
    
    public int GetCurrentTextureId()
    {
        return _animation?.GetCurrentFrame() ?? -1;
    }
    
    public float GetRotation() => _rotationAngle;
    
    public Rectangle GetBounds()
    {
        return new Rectangle((int)X, (int)Y, 6, 6);
    }
}