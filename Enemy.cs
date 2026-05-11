using System.Collections.Generic;
using System.Drawing;

namespace TheAdventure;

public enum EnemyDirection
{
    Down,
    Right,
    Up,
    Left
}

public abstract class Enemy : GameObject
{
    public float X, Y;
    public int Health;
    public int MaxHealth;
    public float Speed;
    public int Width = 32, Height = 32;
    
    protected Animation _currentAnimation = null!;
    protected EnemyDirection _currentDirection = EnemyDirection.Down;
    protected Animation _animationDown = null!;
    protected Animation _animationUp = null!;
    protected Animation _animationLeft = null!;
    protected Animation _animationRight = null!;
    protected float _lastX, _lastY;
    protected EnemyDirection _lastDirection = EnemyDirection.Down;
    
    protected float _worldWidth, _worldHeight;
    
    protected const float PlayerRadius = 20f;
    protected const float EnemyRadius = 14f;
    
    private float _damageFlashTimer = 0f;
    public bool IsFlashing => _damageFlashTimer > 0f;
    public byte FlashIntensityR = 120;
    public byte FlashIntensityG = 120;
    public byte FlashIntensityB = 120;
    
    private float _lastDamageTime = -0.1f;
    private const float DamageCooldown = 0.01f; 
    
    public Enemy(float worldWidth, float worldHeight, int health, float speed)
    {
        _worldWidth = worldWidth;
        _worldHeight = worldHeight;
        Health = health;
        MaxHealth = health;
        Speed = speed;
    }
    
    public virtual void InitializeAnimations(Animation down, Animation up, Animation left, Animation right)
    {
        _animationDown = down;
        _animationUp = up;
        _animationLeft = left;
        _animationRight = right;
        _currentAnimation = _animationDown;
        _currentDirection = EnemyDirection.Down;
        _lastDirection = EnemyDirection.Down;
    }
    
    public EnemyDirection CurrentDirection => _currentDirection;
    
    public virtual void Update(float dt, float playerCenterX, float playerCenterY, List<Enemy> allEnemies)
    {
        if (_damageFlashTimer > 0)
            _damageFlashTimer -= dt;
        
        _lastX = X;
        _lastY = Y;
        
        float enemyCenterX = X + Width / 2;
        float enemyCenterY = Y + Height / 2;
        float dx = playerCenterX - enemyCenterX;
        float dy = playerCenterY - enemyCenterY;
        float distToPlayer = (float)System.Math.Sqrt(dx * dx + dy * dy);
        float attackRange = PlayerRadius + EnemyRadius; 
        
        if (distToPlayer < attackRange)
        {
            return;
        }
        
        float len = distToPlayer;
        float moveX = 0, moveY = 0;
        if (len > 0.01f)
        {
            moveX = dx / len * Speed * dt;
            moveY = dy / len * Speed * dt;
        }
        
        float separationForceX = 0, separationForceY = 0;
        int nearbyCount = 0;
        float minDistance = 20f;
        
        foreach (var other in allEnemies)
        {
            if (other == this) continue;
            float otherCenterX = other.X + other.Width / 2;
            float otherCenterY = other.Y + other.Height / 2;
            float diffX = enemyCenterX - otherCenterX;
            float diffY = enemyCenterY - otherCenterY;
            float dist = (float)System.Math.Sqrt(diffX * diffX + diffY * diffY);
            if (dist < minDistance && dist > 0.01f)
            {
                float force = (minDistance - dist) / minDistance;
                separationForceX += diffX / dist * force * 50f * dt;
                separationForceY += diffY / dist * force * 50f * dt;
                nearbyCount++;
            }
        }
        
        if (nearbyCount > 0)
        {
            moveX += separationForceX;
            moveY += separationForceY;
        }
        
        X += moveX;
        Y += moveY;
        
        X = System.Math.Clamp(X, 0, _worldWidth - Width);
        Y = System.Math.Clamp(Y, 0, _worldHeight - Height);
        
        UpdateDirection();
        
        if (_currentDirection != _lastDirection)
        {
            _currentAnimation?.Reset();
            _lastDirection = _currentDirection;
        }
        
        _currentAnimation?.Update(dt);
    }
    
    protected virtual void UpdateDirection()
    {
        float dx = X - _lastX;
        float dy = Y - _lastY;
        if (System.Math.Abs(dx) < 0.1f && System.Math.Abs(dy) < 0.1f) return;
        
        if (System.Math.Abs(dx) > System.Math.Abs(dy))
        {
            if (dx > 0) { _currentDirection = EnemyDirection.Right; _currentAnimation = _animationRight; }
            else { _currentDirection = EnemyDirection.Left; _currentAnimation = _animationLeft; }
        }
        else
        {
            if (dy > 0) { _currentDirection = EnemyDirection.Down; _currentAnimation = _animationDown; }
            else { _currentDirection = EnemyDirection.Up; _currentAnimation = _animationUp; }
        }
    }
    
    public virtual int GetCurrentTextureId()
    {
        return _currentAnimation?.GetCurrentFrame() ?? -1;
    }
    
    public virtual void TakeDamage(int dmg)
    {
        float currentTime = (float)Environment.TickCount / 1000f;
        if (currentTime - _lastDamageTime < DamageCooldown)
            return; 
        _lastDamageTime = currentTime;
        Health -= dmg;
        if (Health <= 0) IsAlive = false;
        _damageFlashTimer = 0.15f;
    }
    
    public virtual void StartDamageFlash()
    {
        _damageFlashTimer = 0.15f;
    }
    
    public Rectangle GetBounds() => new Rectangle((int)X, (int)Y, Width, Height);
}