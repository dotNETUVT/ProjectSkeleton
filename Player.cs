using System.Drawing;

namespace TheAdventure;

public class Player : GameObject
{
    public float X, Y;
    public int Health = 100;
    public int MaxHealth = 100;
    public float Rotation = 0f;
    public int Width = 64, Height = 64;
    
    public float BaseSpeed = 300f;
    public float SpeedBonus = 1f;
    public float CurrentSpeed => BaseSpeed * SpeedBonus;
    
    public float BaseAttackDelay = 0.15f;
    public float AttackSpeedBonus = 1f;
    public float CurrentAttackDelay => BaseAttackDelay / AttackSpeedBonus;
    
    public int BasePickupRange = 40;
    public float PickupRangeBonus = 1f;
    public int CurrentPickupRange => (int)(BasePickupRange * PickupRangeBonus);
    
    public float DamageBonus = 1f;  
    
    public float RegenPerSecond = 0f;
    private float _regenTimer = 0f;
    public bool AutoAimEnabled = false;
    public int MultiShotCount = 1;
    public float SpreadAngle = 0f;
    
    public bool PiercingEnabled = false;
    public bool ChainLightningEnabled = false;
    public float ChainLightningRadius = 150f;
    public float ChainLightningDamagePercent = 0.5f; 
    
    public float ShootCooldown = 0f;
    
    public int Level = 1;
    public int CurrentXP = 0;
    public int XPToNextLevel = 100;
    
    public event System.Action<int> OnLevelUp = null!;
    
    private Animation _currentAnimation = null!;
    private Animation _animRight = null!, _animRightDown = null!, _animDown = null!, _animLeftDown = null!,
                     _animLeft = null!, _animLeftUp = null!, _animUp = null!, _animRightUp = null!;
    private bool _isMoving = false;
    
    public void InitializeAnimations(Animation right, Animation rightDown, Animation down, Animation leftDown,
                                     Animation left, Animation leftUp, Animation up, Animation rightUp)
    {
        _animRight = right; _animRightDown = rightDown; _animDown = down; _animLeftDown = leftDown;
        _animLeft = left; _animLeftUp = leftUp; _animUp = up; _animRightUp = rightUp;
        _currentAnimation = _animDown;
    }
    
    public void UpdatePosition(float dt, bool up, bool down, bool left, bool right, float worldWidth, float worldHeight)
    {
        float spd = CurrentSpeed * dt;
        float oldX = X, oldY = Y;
        if (left) X -= spd;
        if (right) X += spd;
        if (up) Y -= spd;
        if (down) Y += spd;
        _isMoving = (Math.Abs(X - oldX) > 0.01f || Math.Abs(Y - oldY) > 0.01f);
        X = Math.Clamp(X, 0, worldWidth - Width);
        Y = Math.Clamp(Y, 0, worldHeight - Height);
    }
    
    public void UpdateAnimation(float mouseX, float mouseY)
    {
        float dx = mouseX - (X + Width / 2);
        float dy = mouseY - (Y + Height / 2);
        float angle = (float)Math.Atan2(dy, dx);
        float deg = angle * (180f / (float)Math.PI);
        if (deg < 0) deg += 360;
        // AI-generated
        if (deg >= 337.5f || deg < 22.5f) _currentAnimation = _animRight;
        else if (deg >= 22.5f && deg < 67.5f) _currentAnimation = _animRightDown;
        else if (deg >= 67.5f && deg < 112.5f) _currentAnimation = _animDown;
        else if (deg >= 112.5f && deg < 157.5f) _currentAnimation = _animLeftDown;
        else if (deg >= 157.5f && deg < 202.5f) _currentAnimation = _animLeft;
        else if (deg >= 202.5f && deg < 247.5f) _currentAnimation = _animLeftUp;
        else if (deg >= 247.5f && deg < 292.5f) _currentAnimation = _animUp;
        else if (deg >= 292.5f && deg < 337.5f) _currentAnimation = _animRightUp;
    }// end AI-generated
    
    public void UpdateAnimationFrame(float dt)
    {
        if (_currentAnimation == null) return;
        if (_isMoving)
            _currentAnimation.Update(dt);
        else
            _currentAnimation.Reset();
    }
    
    public int GetCurrentTextureId() => _currentAnimation?.GetCurrentFrame() ?? -1;
    
    public void SetRotation(float mx, float my)
    {
        float dx = mx - (X + Width / 2);
        float dy = my - (Y + Height / 2);
        Rotation = (float)Math.Atan2(dy, dx);
    }
    
    public void UpdateRegen(float dt)
    {
        if (RegenPerSecond <= 0) return;
        _regenTimer += dt;
        if (_regenTimer >= 1.0f)
        {
            _regenTimer = 0;
            Health = Math.Min(Health + (int)RegenPerSecond, MaxHealth);
        }
    }
    
    public bool CanShoot(float dt)
    {
        if (ShootCooldown <= 0)
        {
            ShootCooldown = CurrentAttackDelay;
            return true;
        }
        ShootCooldown -= dt;
        return false;
    }
    
    public void TakeDamage(int dmg)
    {
        Health -= dmg;
        if (Health < 0) Health = 0;
    }
    
    public void AddXP(int amount)
    {
        CurrentXP += amount;
        while (CurrentXP >= XPToNextLevel)
        {
            CurrentXP -= XPToNextLevel;
            Level++;
            XPToNextLevel = (int)(XPToNextLevel * 1.3f);
            if (XPToNextLevel < 1) XPToNextLevel = 1;
            OnLevelUp?.Invoke(Level);
        }
    }
    
    public void ApplyAbility(Ability ability)
    {
        switch (ability.Type)
        {
            case "maxHealth":
                MaxHealth += (int)ability.Value;
                Health += (int)ability.Value;
                break;
            case "speed":
                SpeedBonus += ability.Value;
                break;
            case "attackSpeed":
                AttackSpeedBonus += ability.Value;
                break;
            case "pickupRange":
                PickupRangeBonus += ability.Value;
                break;
            case "regen":
                RegenPerSecond += ability.Value;
                break;
            case "autoAim":
                AutoAimEnabled = ability.Value > 0;
                break;
            case "multiShot":
                MultiShotCount += (int)ability.Value;
                break;
            case "spreadShot":
                SpreadAngle = ability.Value * (float)Math.PI / 180f;
                break;
            case "damage":
                DamageBonus += ability.Value;
                break;
            case "piercing":
                PiercingEnabled = ability.Value > 0;
                break;
            case "chainLightning":
                ChainLightningEnabled = ability.Value > 0;
                break;
        }
    }
    
    public Rectangle GetBounds() => new Rectangle((int)X, (int)Y, Width, Height);
}