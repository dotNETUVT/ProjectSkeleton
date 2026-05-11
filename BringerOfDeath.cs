using System.Collections.Generic;

namespace TheAdventure;

public class BringerOfDeath : Enemy
{
    public int XPValue { get; private set; } = 100;
    private Animation _walkAnim = null!;
    private Animation _castAnim = null!;

    private float _castCooldown = 0f;
    private float _castInterval = 2.0f;
    private float _attackRange = 600f; 
    
    public bool FlipHorizontal { get; private set; } = false;
    
    public BringerOfDeath(float worldWidth, float worldHeight) 
        : base(worldWidth, worldHeight, 500, 60f)
    {
        Width = 70;
        Height = 93;
        Speed = 120f; 
    }
    
    public void InitializeAnimations(Animation walkAnim, Animation castAnim)
    {
        _walkAnim = walkAnim;
        _castAnim = castAnim;
        _currentAnimation = _walkAnim;
    }
    
    public override void Update(float dt, float playerCenterX, float playerCenterY, List<Enemy> allEnemies)
    {
        _lastX = X;
        _lastY = Y;
        
        float enemyCenterX = X + Width / 2;
        float enemyCenterY = Y + Height / 2;
        float dx = playerCenterX - enemyCenterX;
        float dy = playerCenterY - enemyCenterY;
        float distToPlayer = (float)System.Math.Sqrt(dx * dx + dy * dy);
        float stopRange = PlayerRadius + EnemyRadius;
        
        if (_castCooldown > 0)
            _castCooldown -= dt;
        
        if (System.Math.Abs(dx) > System.Math.Abs(dy))
            _currentDirection = dx > 0 ? EnemyDirection.Right : EnemyDirection.Left;
        else
            _currentDirection = dy > 0 ? EnemyDirection.Down : EnemyDirection.Up;
        
        if (_currentDirection == EnemyDirection.Right)
            FlipHorizontal = true;
        else if (_currentDirection == EnemyDirection.Left)
            FlipHorizontal = false;
        
        if (distToPlayer < _attackRange && distToPlayer > stopRange)
        {
            _currentAnimation = _castAnim;
            if (_castCooldown <= 0)
            {
                _castCooldown = _castInterval;
                float normX = dx, normY = dy;
                float len = distToPlayer;
                if (len > 0.01f) { normX /= len; normY /= len; }
                OnShoot?.Invoke(enemyCenterX, enemyCenterY, normX, normY);
            }
        }
        else
        {
            if (distToPlayer > _attackRange)
            {
                float len = distToPlayer;
                if (len > 0.01f)
                {
                    float moveX = dx / len * Speed * dt;
                    float moveY = dy / len * Speed * dt;
                    X += moveX;
                    Y += moveY;
                }
            }
            _currentAnimation = _walkAnim;
        }
        
        X = System.Math.Clamp(X, 0, _worldWidth - Width);
        Y = System.Math.Clamp(Y, 0, _worldHeight - Height);
        
        _currentAnimation?.Update(dt);
    }
    
    public override int GetCurrentTextureId()
    {
        return _currentAnimation?.GetCurrentFrame() ?? -1;
    }
    
    public event System.Action<float, float, float, float> OnShoot = null!;
}