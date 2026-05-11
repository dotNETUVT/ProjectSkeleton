using System.Collections.Generic;

namespace TheAdventure;

public class Necromancer : Enemy
{
    public int XPValue { get; private set; } = 500;
    private Animation _walkAnim = null!;
    private Animation _summonAnim = null!;
    private Animation _attackAnim = null!;
    private float _summonCooldown = 0f;
    private float _attackCooldown = 0f;
    private float _summonInterval = 3f;
    private float _attackInterval = 1f;
    private bool _isSummoning = false;
    private bool _isAttacking = false;
    private float _stateTimer = 0f;
    private float _attackRange = 800f; 
    private Random _rand = new Random();
    
    public bool FlipHorizontal { get; private set; } = false;
    
    public Necromancer(float worldWidth, float worldHeight) 
        : base(worldWidth, worldHeight, 3000, 40f)
    {
        Width = 42;
        Height = 73;
        Speed = 80f; 
    }
    
    public void InitializeAnimations(Animation walk, Animation summon, Animation attack)
    {
        _walkAnim = walk;
        _summonAnim = summon;
        _attackAnim = attack;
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
        
        if (_summonCooldown > 0) _summonCooldown -= dt;
        if (_attackCooldown > 0) _attackCooldown -= dt;
        
        if (System.Math.Abs(dx) > System.Math.Abs(dy))
            _currentDirection = dx > 0 ? EnemyDirection.Right : EnemyDirection.Left;
        else
            _currentDirection = dy > 0 ? EnemyDirection.Down : EnemyDirection.Up;
        
        FlipHorizontal = (_currentDirection == EnemyDirection.Left);
        
        if (_isSummoning)
        {
            _stateTimer -= dt;
            if (_stateTimer <= 0)
            {
                _isSummoning = false;
                _currentAnimation = _walkAnim;
            }
            else
            {
                _currentAnimation = _summonAnim;
            }
        }
        else if (_isAttacking)
        {
            _stateTimer -= dt;
            if (_stateTimer <= 0)
            {
                _isAttacking = false;
                _currentAnimation = _walkAnim;
            }
            else
            {
                _currentAnimation = _attackAnim;
            }
        }
        // AI-generated
        if (!_isSummoning && !_isAttacking && _summonCooldown <= 0 && distToPlayer < _attackRange)
        {
            _isSummoning = true;
            _stateTimer = _summonAnim.FrameDuration * _summonAnim.FrameTextureIds.Count;
            _summonCooldown = _summonInterval;
            SummonMinions();
        }
        else if (!_isSummoning && !_isAttacking && _attackCooldown <= 0 && distToPlayer < _attackRange && distToPlayer > stopRange)
        {
            _isAttacking = true;
            _stateTimer = _attackAnim.FrameDuration * _attackAnim.FrameTextureIds.Count;
            _attackCooldown = _attackInterval;
            float normX = dx, normY = dy;
            float len = distToPlayer;
            if (len > 0.01f) { normX /= len; normY /= len; }
            OnShoot?.Invoke(enemyCenterX, enemyCenterY, normX, normY);
        }
        else if (!_isSummoning && !_isAttacking && distToPlayer > _attackRange)
        {
            float len = distToPlayer;
            if (len > 0.01f)
            {
                float moveX = dx / len * Speed * dt;
                float moveY = dy / len * Speed * dt;
                X += moveX;
                Y += moveY;
            }
            _currentAnimation = _walkAnim;
        }
        
        X = System.Math.Clamp(X, 0, _worldWidth - Width);
        Y = System.Math.Clamp(Y, 0, _worldHeight - Height);
        
        _currentAnimation?.Update(dt);
    }// end AI-generated
    
    private void SummonMinions()
    {
        var types = new List<string> { "mage", "bringerOfDeath", "skeleton", "zombie" };
        var weights = new List<float> { 0.4f, 0.3f, 0.2f, 0.1f };
        for (int i = 0; i < 4; i++)
        {
            string chosenType = SelectRandomType(types, weights);
            float angle = (float)(_rand.NextDouble() * 2 * System.Math.PI);
            float radius = 80f;
            float spawnX = X + Width/2 + (float)System.Math.Cos(angle) * radius;
            float spawnY = Y + Height/2 + (float)System.Math.Sin(angle) * radius;
            OnSummon?.Invoke(chosenType, spawnX, spawnY);
        }
    }
    
    private string SelectRandomType(List<string> types, List<float> weights)
    {
        float total = 0;
        foreach (var w in weights) total += w;
        float r = (float)_rand.NextDouble() * total;
        float cum = 0;
        for (int i = 0; i < types.Count; i++)
        {
            cum += weights[i];
            if (r <= cum) return types[i];
        }
        return types[0];
    }
    
    public override int GetCurrentTextureId()
    {
        return _currentAnimation?.GetCurrentFrame() ?? -1;
    }
    
    public event System.Action<float, float, float, float> OnShoot = null!;
    public event System.Action<string, float, float> OnSummon = null!;
}