using System.Collections.Generic;

namespace TheAdventure;

public class Mage : Enemy
{
    public int XPValue { get; private set; } = 30;
    private Animation _runAnim = null!;
    private Animation _attackAnim = null!;

    private float _attackCooldown = 0f;
    private float _attackInterval = 1f;
    
    public bool FlipHorizontal { get; private set; } = false;
    
    public Mage(float worldWidth, float worldHeight) 
        : base(worldWidth, worldHeight, 300, 80f)
    {
        Width = 256;
        Height = 256;
        Speed = 160f; 
    }
    
    public void InitializeAnimations(Animation runAnim, Animation attackAnim)
    {
        _runAnim = runAnim;
        _attackAnim = attackAnim;
        _currentAnimation = _runAnim;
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
        float attackRange = 400f; 
        float stopRange = PlayerRadius + EnemyRadius;
        
        if (_attackCooldown > 0)
            _attackCooldown -= dt;
        
        if (System.Math.Abs(dx) > System.Math.Abs(dy))
        {
            _currentDirection = dx > 0 ? EnemyDirection.Right : EnemyDirection.Left;
            FlipHorizontal = (_currentDirection == EnemyDirection.Left);
        }
        else
        {
            _currentDirection = dy > 0 ? EnemyDirection.Down : EnemyDirection.Up;
        }
        
        if (distToPlayer < attackRange && distToPlayer > stopRange)
        {
            _currentAnimation = _attackAnim;
            if (_attackCooldown <= 0)
            {
                _attackCooldown = _attackInterval;
                OnShoot?.Invoke(enemyCenterX, enemyCenterY, dx, dy);
            }
        }
        else
        {
            if (distToPlayer > attackRange)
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
            _currentAnimation = _runAnim;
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