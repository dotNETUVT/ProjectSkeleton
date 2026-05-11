using System.Collections.Generic;
using System.Linq;
using System.Drawing;

namespace TheAdventure;

public class GameLogic
{
    private const float WorldWidth = 4000f;
    private const float WorldHeight = 2200f;
    
    private Player _player = null!;
    private List<Enemy> _enemies = new();
    private List<Bullet> _bullets = new();
    private List<DropItem> _drops = new();
    private Camera _camera = null!;
    
    private int _score = 0;
    private HighScoreManager _highScoreManager = null!;
    private int _textureId;
    private GameRenderer.TextureInfo _texInfo;
    private Random _rand = new Random();
    private bool _gameOver = false;
    private Animation _bulletAnimation = null!;
    
    private int _backgroundTextureId = -1;
    private int _healthDropTextureId = -1;
    private int _xpDropTextureId = -1;
    private int _hpFrameTextureId = -1;
    
    private WaveManager _waveManager = null!;
    private bool _waveJustCompleted = false;
    
    private Animation _zombieDownAnim = null!, _zombieUpAnim = null!, _zombieLeftAnim = null!, _zombieRightAnim = null!;
    private bool _zombieAnimationsLoaded = false;
    
    private Animation _skeletonDownAnim = null!, _skeletonUpAnim = null!, _skeletonLeftAnim = null!, _skeletonRightAnim = null!;
    private bool _skeletonAnimationsLoaded = false;
    
    private Animation _mageRunAnim = null!, _mageAttackAnim = null!;
    private Animation _mageBulletAnim = null!;
    private bool _mageAnimationsLoaded = false;
    private List<MageBullet> _mageBullets = new();
    
    private Animation _bringerWalkAnim = null!, _bringerCastAnim = null!;
    private Animation _bringerBulletAnim = null!;
    private bool _bringerAnimationsLoaded = false;
    private List<BringerOfDeathBullet> _bringerBullets = new();
    
    private Animation _necromancerWalkAnim = null!, _necromancerSummonAnim = null!, _necromancerAttackAnim = null!;
    private Animation _necromancerBulletAnim = null!;
    private bool _necromancerAnimationsLoaded = false;
    private List<NecromancerBullet> _necromancerBullets = new();
    
    private Animation _playerRight = null!, _playerRightDown = null!, _playerDown = null!, _playerLeftDown = null!,
                     _playerLeft = null!, _playerLeftUp = null!, _playerUp = null!, _playerRightUp = null!;
    private bool _playerAnimationsLoaded = false;
    
    private UIText _remainingEnemiesText = null!;
    private UIText _levelText = null!;
    private UIText _waveNumberText = null!;
    private HealthBar _healthBar = null!;
    private UIPlayerStats _playerStats = null!;
    private UpgradeMenu _upgradeMenu = null!;
    private bool _isLevelingUp = false;
    private LevelManager _levelManager = null!;
    
    private float _invincibleTimer = 0f;
    private bool IsInvincible => _invincibleTimer > 0f;
    
    private GameRenderer _renderer = null!;
    private SettingsMenu _settingsMenu = null!;
    private ResultsMenu _resultsMenu = null!;
    private GameStats _gameStats = null!;
    private DateTime _gameStartTime;
    private int _totalEnemiesDefeated;
    private int _totalDamageDealt;
    private int _totalXPCollected;
    private bool _gameOverMenuActive = false;
    private int _waveKilledCount = 0;
    private float _escapeCooldown = 0f;
    
    public Camera CurrentCamera => _camera;
    public int BackgroundTextureId => _backgroundTextureId;
    public float WorldWidthConst => WorldWidth;
    public float WorldHeightConst => WorldHeight;
    private float _blinkTimer = 0f;
    private const float BlinkInterval = 0.25f;
    
    public event Action OnExitToMenu = null!;
    
    public void InitializeGame(GameRenderer renderer, int windowWidth, int windowHeight)
    {
        _renderer = renderer;
        _gameStartTime = DateTime.Now;
        
        _textureId = renderer.LoadTexture("image.png", out _texInfo);
        int bgIndex = _rand.Next(1, 4);
        _backgroundTextureId = renderer.LoadTexture($"Content/Bg_Main_Level/Level_bg_{bgIndex}.png", out _);
        _bulletAnimation = BulletAnimationLoader.LoadAnimation(renderer);
        
        _healthDropTextureId = renderer.LoadTexture("Content/In_Game_Texture/Health.png", out _);
        _xpDropTextureId = renderer.LoadTexture("Content/In_Game_Texture/XP.png", out _);
        
        _hpFrameTextureId = renderer.LoadTexture("Content/UI/HP_Frame.png", out _);
        _healthBar = new HealthBar(_hpFrameTextureId, 20, 20, 500, 180, 40, 40, 460, 130);
        
        _camera = new Camera(windowWidth, windowHeight);
        _player = new Player { X = WorldWidth / 2, Y = WorldHeight / 2 };
        _player.OnLevelUp += OnLevelUp;
        
        var playerAnims = PlayerAnimationLoader.LoadAnimations(renderer);
        _playerRight = playerAnims.right;
        _playerRightDown = playerAnims.rightDown;
        _playerDown = playerAnims.down;
        _playerLeftDown = playerAnims.leftDown;
        _playerLeft = playerAnims.left;
        _playerLeftUp = playerAnims.leftUp;
        _playerUp = playerAnims.up;
        _playerRightUp = playerAnims.rightUp;
        _playerAnimationsLoaded = true;
        if (_playerAnimationsLoaded)
            _player.InitializeAnimations(_playerRight, _playerRightDown, _playerDown,
                                         _playerLeftDown, _playerLeft, _playerLeftUp,
                                         _playerUp, _playerRightUp);
        
        var zombieAnims = ZombieAnimationLoader.LoadAnimations(renderer);
        _zombieDownAnim = zombieAnims.down;
        _zombieUpAnim = zombieAnims.up;
        _zombieLeftAnim = zombieAnims.left;
        _zombieRightAnim = zombieAnims.right;
        _zombieAnimationsLoaded = true;
        
        var skeletonAnims = SkeletonAnimationLoader.LoadAnimations(renderer);
        _skeletonDownAnim = skeletonAnims.down;
        _skeletonUpAnim = skeletonAnims.up;
        _skeletonLeftAnim = skeletonAnims.left;
        _skeletonRightAnim = skeletonAnims.right;
        _skeletonAnimationsLoaded = true;
        
        _mageBulletAnim = MageBulletAnimationLoader.LoadAnimation(renderer);
        var mageAnims = MageAnimationLoader.LoadAnimations(renderer);
        _mageRunAnim = mageAnims.run;
        _mageAttackAnim = mageAnims.attack;
        _mageAnimationsLoaded = true;
        
        _bringerBulletAnim = BringerOfDeathBulletAnimationLoader.LoadAnimation(renderer);
        var bringerAnims = BringerOfDeathAnimationLoader.LoadAnimations(renderer);
        _bringerWalkAnim = bringerAnims.walk;
        _bringerCastAnim = bringerAnims.cast;
        _bringerAnimationsLoaded = true;
        
        _necromancerBulletAnim = NecromancerBulletAnimationLoader.LoadAnimation(renderer);
        var necroAnims = NecromancerAnimationLoader.LoadAnimations(renderer);
        _necromancerWalkAnim = necroAnims.walk;
        _necromancerSummonAnim = necroAnims.summon;
        _necromancerAttackAnim = necroAnims.attack;
        _necromancerAnimationsLoaded = true;
        
        _waveManager = new WaveManager();
        _waveManager.OnWaveComplete += (msg) => { _waveJustCompleted = true; };
        _waveManager.StartFirstWave();
        
        _remainingEnemiesText = new UIText("", 700, 20, 24, Color.Yellow);
        _levelText = new UIText("", 30, 200, 32, Color.Yellow);
        _waveNumberText = new UIText("Wave: 1", windowWidth / 2, 30, 28, Color.Yellow);
        
        _playerStats = new UIPlayerStats();
        _upgradeMenu = new UpgradeMenu();
        _upgradeMenu.LoadTextures(renderer); 
        _upgradeMenu.OnAbilitySelected += ApplyAbility;
        _levelManager = new LevelManager();
        _highScoreManager = new HighScoreManager();
        _settingsMenu = new SettingsMenu();
        _settingsMenu.LoadTextures(renderer);
        _settingsMenu.OnBack += () => _settingsMenu.Hide();
        _settingsMenu.OnApply += () => _settingsMenu.Hide();
        _settingsMenu.OnExit += () => {
            _settingsMenu.Hide();
            RestartGame();           
            OnExitToMenu?.Invoke();  
        };
        _resultsMenu = new ResultsMenu();
        _resultsMenu.LoadTextures(renderer);
        _resultsMenu.OnPlayAgain += () => RestartGame();
        _resultsMenu.OnExit += () => {
            RestartGame();         
            OnExitToMenu?.Invoke();
        };
    }
    
    private void OnLevelUp(int newLevel)
    {
        var availableAbilities = _levelManager.GetAbilitiesForLevel(newLevel);
        availableAbilities.RemoveAll(a => a == null);
        if (availableAbilities != null && availableAbilities.Count >= 1)
        {
            _isLevelingUp = true;
            int take = Math.Min(3, availableAbilities.Count);
            _upgradeMenu.Show(availableAbilities.Take(take).ToList(), _camera.ViewWidth, _camera.ViewHeight);
        }
    }
    
    private void ApplyAbility(Ability ability)
    {
        _player.ApplyAbility(ability);
        _isLevelingUp = false;
    }
    
    public HealthBar GetHealthBar() => _healthBar;
    public int GetPlayerHealth() => _player?.Health ?? 0;
    public int GetPlayerMaxHealth() => _player?.MaxHealth ?? 100;
    public int GetHighScore() => _highScoreManager?.CurrentHighScore ?? 0;
    public bool IsNewHighScore() => _highScoreManager?.IsNewHighScore ?? false;
    
    public void SetWindowSize(int width, int height)
    {
        if (_remainingEnemiesText != null)
            _remainingEnemiesText.X = width - 180;
        if (_levelText != null)
        {
            _levelText.X = 30;
            _levelText.Y = 200;
        }
        if (_waveNumberText != null)
            _waveNumberText.X = width / 2;
        if (_resultsMenu != null)
            _resultsMenu.SetWindowSize(width, height);
    }
    
    public IEnumerable<UIText> GetUITexts()
    {
        yield return _remainingEnemiesText;
        yield return _levelText;
        yield return _waveNumberText;
        foreach (var text in _playerStats.GetUITexts())
            yield return text;
    }
    // AI-generated
    private void SpawnEnemyByType(string type)
    {
        const int maxAttempts = 50;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float x = (float)_rand.NextDouble() * WorldWidth;
            float y = (float)_rand.NextDouble() * WorldHeight;
            if (IsOutsideCamera(x, y, 32, 32))
            {
                Enemy? enemy = null;
                if (type == "normal" || type == "zombie")
                {
                    var z = new Zombie(WorldWidth, WorldHeight);
                    if (_zombieAnimationsLoaded)
                        z.InitializeAnimations(_zombieDownAnim, _zombieUpAnim, _zombieLeftAnim, _zombieRightAnim);
                    enemy = z;
                }
                else if (type == "skeleton")
                {
                    var s = new NormalSkeleton(WorldWidth, WorldHeight, 80, 130f);
                    if (_skeletonAnimationsLoaded)
                        s.InitializeAnimations(_skeletonDownAnim, _skeletonUpAnim, _skeletonLeftAnim, _skeletonRightAnim);
                    enemy = s;
                }
                else if (type == "mage")
                {
                    var m = new Mage(WorldWidth, WorldHeight);
                    if (_mageAnimationsLoaded)
                        m.InitializeAnimations(_mageRunAnim, _mageAttackAnim);
                    m.OnShoot += (sx, sy, dirX, dirY) => {
                        float len = (float)System.Math.Sqrt(dirX * dirX + dirY * dirY);
                        if (len > 0.01f) { dirX /= len; dirY /= len; }
                        _mageBullets.Add(new MageBullet(sx, sy, dirX, dirY, WorldWidth, WorldHeight, _mageBulletAnim));
                    };
                    enemy = m;
                }
                else if (type == "bringerOfDeath")
                {
                    var b = new BringerOfDeath(WorldWidth, WorldHeight);
                    if (_bringerAnimationsLoaded)
                        b.InitializeAnimations(_bringerWalkAnim, _bringerCastAnim);
                    b.OnShoot += (sx, sy, dirX, dirY) => {
                        _bringerBullets.Add(new BringerOfDeathBullet(sx, sy, dirX, dirY, WorldWidth, WorldHeight, _bringerBulletAnim));
                    };
                    enemy = b;
                }
                else if (type == "necromancer")
                {
                    var n = new Necromancer(WorldWidth, WorldHeight);
                    if (_necromancerAnimationsLoaded)
                        n.InitializeAnimations(_necromancerWalkAnim, _necromancerSummonAnim, _necromancerAttackAnim);
                    n.OnShoot += (sx, sy, dirX, dirY) => {
                        _necromancerBullets.Add(new NecromancerBullet(sx, sy, dirX, dirY, WorldWidth, WorldHeight, _necromancerBulletAnim));
                    };
                    n.OnSummon += (spawnType, spawnX, spawnY) => {
                        SpawnEnemyAtPosition(spawnType, spawnX, spawnY);
                    };
                    enemy = n;
                }
                if (enemy != null)
                {
                    float multiplier = _waveManager.CurrentHealthMultiplier;
                    enemy.MaxHealth = (int)(enemy.MaxHealth * multiplier);
                    enemy.Health = enemy.MaxHealth;
                    enemy.X = x;
                    enemy.Y = y;
                    _enemies.Add(enemy);
                    return;
                }
            }
        }
        var fallback = new Zombie(WorldWidth, WorldHeight);
        fallback.X = _camera.X + _camera.ViewWidth + 100;
        fallback.Y = _camera.Y + _camera.ViewHeight + 100;
        if (_zombieAnimationsLoaded)
            fallback.InitializeAnimations(_zombieDownAnim, _zombieUpAnim, _zombieLeftAnim, _zombieRightAnim);
        float multiplierFallback = _waveManager.CurrentHealthMultiplier;
        fallback.MaxHealth = (int)(fallback.MaxHealth * multiplierFallback);
        fallback.Health = fallback.MaxHealth;
        _enemies.Add(fallback);
    }
    // end AI-generated
    private void SpawnEnemyAtPosition(string type, float x, float y)
    {
        Enemy? enemy = null;
        if (type == "zombie")
        {
            var z = new Zombie(WorldWidth, WorldHeight);
            if (_zombieAnimationsLoaded)
                z.InitializeAnimations(_zombieDownAnim, _zombieUpAnim, _zombieLeftAnim, _zombieRightAnim);
            enemy = z;
        }
        else if (type == "skeleton")
        {
            var s = new NormalSkeleton(WorldWidth, WorldHeight, 80, 130f);
            if (_skeletonAnimationsLoaded)
                s.InitializeAnimations(_skeletonDownAnim, _skeletonUpAnim, _skeletonLeftAnim, _skeletonRightAnim);
            enemy = s;
        }
        else if (type == "mage")
        {// AI-generated
            var m = new Mage(WorldWidth, WorldHeight);
            if (_mageAnimationsLoaded)
                m.InitializeAnimations(_mageRunAnim, _mageAttackAnim);
            m.OnShoot += (sx, sy, dirX, dirY) => {
                float len = (float)System.Math.Sqrt(dirX * dirX + dirY * dirY);
                if (len > 0.01f) { dirX /= len; dirY /= len; }
                _mageBullets.Add(new MageBullet(sx, sy, dirX, dirY, WorldWidth, WorldHeight, _mageBulletAnim));
            };
            enemy = m;
        }
        else if (type == "bringerOfDeath")
        {
            var b = new BringerOfDeath(WorldWidth, WorldHeight);
            if (_bringerAnimationsLoaded)
                b.InitializeAnimations(_bringerWalkAnim, _bringerCastAnim);
            b.OnShoot += (sx, sy, dirX, dirY) => {
                _bringerBullets.Add(new BringerOfDeathBullet(sx, sy, dirX, dirY, WorldWidth, WorldHeight, _bringerBulletAnim));
            };
            enemy = b;
        }
        if (enemy != null)
        {
            float multiplier = _waveManager.CurrentHealthMultiplier;
            enemy.MaxHealth = (int)(enemy.MaxHealth * multiplier);
            enemy.Health = enemy.MaxHealth;
            enemy.X = x - enemy.Width / 2;
            enemy.Y = y - enemy.Height / 2;
            _enemies.Add(enemy);
        }// end AI-generated
    }
    
    private void SpawnHealthDrop(float x, float y)
    {
        if (_rand.NextDouble() < 0.05f)
        {
            int texWidth = 32, texHeight = 32;
            if (_renderer != null)
                _renderer.TryGetTextureSize(_healthDropTextureId, out texWidth, out texHeight);
            var drop = new HealthDrop(x, y, _healthDropTextureId, 10, texWidth, texHeight);
            _drops.Add(drop);
        }
    }
    
    private void SpawnXPDrop(float x, float y, int xpAmount)
    {
        int texWidth = 32, texHeight = 32;
        if (_renderer != null)
            _renderer.TryGetTextureSize(_xpDropTextureId, out texWidth, out texHeight);
        var drop = new XPDrop(x, y, _xpDropTextureId, xpAmount, texWidth, texHeight);
        _drops.Add(drop);
    }
    
    private bool IsOutsideCamera(float x, float y, int width, int height)
    {
        return !(x + width > _camera.X && 
                 x < _camera.X + _camera.ViewWidth &&
                 y + height > _camera.Y && 
                 y < _camera.Y + _camera.ViewHeight);
    }
    
    public void ProcessFrame(float dt, InputLogic input)
    {
        if (_escapeCooldown > 0)
            _escapeCooldown -= dt;
        
        if (input.PressedEscape && _escapeCooldown <= 0)
        {
            _escapeCooldown = 0.2f;
            if (_settingsMenu.IsActive)
                _settingsMenu.Hide();
            else if (!_isLevelingUp && !_resultsMenu.IsActive)
                _settingsMenu.Show(_camera.ViewWidth, _camera.ViewHeight);
        }
        
        if (_settingsMenu.IsActive)
        {
            _settingsMenu.Update(input);
            return;
        }
        
        if (_resultsMenu.IsActive)
        {
            _resultsMenu.Update(input);
            return;
        }
        
        if (_gameOver)
            return;
        
        if (_isLevelingUp)
        {
            _upgradeMenu.Update(input);
            return;
        }
        
        if (_invincibleTimer > 0)
        {
            _invincibleTimer -= dt;
            _blinkTimer += dt;
            if (_blinkTimer >= BlinkInterval)
                _blinkTimer -= BlinkInterval;
        }
        else
        {
            _blinkTimer = 0f;
        }
        
        _player.UpdatePosition(dt, input.MoveUp, input.MoveDown, input.MoveLeft, input.MoveRight, WorldWidth, WorldHeight);
        _camera.Follow(_player.X, _player.Y, WorldWidth, WorldHeight);
        
        float worldMouseX = _camera.X + input.MouseX;
        float worldMouseY = _camera.Y + input.MouseY;
        
        _player.UpdateAnimation(worldMouseX, worldMouseY);
        _player.UpdateAnimationFrame(dt);
        _player.SetRotation(worldMouseX, worldMouseY);
        
        if (input.Shoot && _player.CanShoot(dt))
        {
            float centerX = _player.X + _player.Width / 2;
            float centerY = _player.Y + _player.Height / 2;
            float offset = 20f;
            float playerAngle = _player.Rotation;
            Enemy? targetEnemy = null;
            // AI-generated
            if (_player.AutoAimEnabled && _enemies.Count > 0)
            {
                float minDist = float.MaxValue;
                float halfCone = 45f * (float)Math.PI / 180f;
                foreach (var e in _enemies)
                {
                    float ex = e.X + e.Width/2;
                    float ey = e.Y + e.Height/2;
                    float dx = ex - centerX;
                    float dy = ey - centerY;
                    float distToEnemy = dx*dx + dy*dy;
                    float angleToEnemy = (float)Math.Atan2(dy, dx);
                    float angleDiff = Math.Abs(angleToEnemy - playerAngle);
                    if (angleDiff > Math.PI) angleDiff = 2 * (float)Math.PI - angleDiff;
                    if (angleDiff <= halfCone && distToEnemy < minDist)
                    {
                        minDist = distToEnemy;
                        targetEnemy = e;
                    }
                }
            }// end AI-generated
            
            int shots = Math.Max(1, _player.MultiShotCount);
            float spread = _player.SpreadAngle;
            
            for (int s = 0; s < shots; s++)
            {
                float angle;
                if (shots == 1 || spread == 0)
                    angle = _player.Rotation;
                else
                {
                    float t = (float)s / (shots - 1) - 0.5f;
                    angle = _player.Rotation + t * spread;
                }
                float directionX = (float)Math.Cos(angle);
                float directionY = (float)Math.Sin(angle);
                float spawnX = centerX + directionX * offset;
                float spawnY = centerY + directionY * offset;
                if (_player.AutoAimEnabled && targetEnemy != null)
                    _bullets.Add(new Bullet(spawnX, spawnY, angle, WorldWidth, WorldHeight, _bulletAnimation, targetEnemy));
                else
                    _bullets.Add(new Bullet(spawnX, spawnY, angle, WorldWidth, WorldHeight, _bulletAnimation));
            }
        }
        
        _player.UpdateRegen(dt);
        
        float playerCenterX = _player.X + _player.Width / 2;
        float playerCenterY = _player.Y + _player.Height / 2 - 8f;
        
        var enemiesCopy = _enemies.ToList();
        foreach (var e in enemiesCopy)
            e.Update(dt, playerCenterX, playerCenterY, _enemies);
        
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            _bullets[i].Update(dt);
            if (!_bullets[i].IsAlive)
                _bullets.RemoveAt(i);
        }
        
        for (int i = _mageBullets.Count - 1; i >= 0; i--)
        {
            _mageBullets[i].Update(dt);
            if (!_mageBullets[i].IsAlive)
                _mageBullets.RemoveAt(i);
        }
        
        for (int i = _bringerBullets.Count - 1; i >= 0; i--)
        {
            _bringerBullets[i].Update(dt);
            if (!_bringerBullets[i].IsAlive)
                _bringerBullets.RemoveAt(i);
        }
        
        for (int i = _necromancerBullets.Count - 1; i >= 0; i--)
        {
            _necromancerBullets[i].Update(dt);
            if (!_necromancerBullets[i].IsAlive)
                _necromancerBullets.RemoveAt(i);
        }
        
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            var b = _bullets[i];
            bool bulletAlive = true;
            bool hitOccurred = false;
            HashSet<Enemy> hitEnemiesThisIteration = new HashSet<Enemy>();
            List<Enemy> enemiesToRemove = new List<Enemy>();
            
            for (int j = _enemies.Count - 1; j >= 0; j--)
            {
                var e = _enemies[j];
                if (hitEnemiesThisIteration.Contains(e))
                    continue;
                // AI-generated    
                if (RectsIntersect(b.GetBounds(), e.GetBounds()))
                {
                    int damage = (int)(25 * _player.DamageBonus);
                    e.TakeDamage(damage);
                    hitOccurred = true;
                    hitEnemiesThisIteration.Add(e);
                    
                    if (_player.ChainLightningEnabled)
                    {
                        float centerX = e.X + e.Width / 2;
                        float centerY = e.Y + e.Height / 2;
                        List<Enemy> chainTargets = new List<Enemy>();
                        foreach (var other in _enemies)
                        {
                            if (other == e) continue;
                            float otherX = other.X + other.Width / 2;
                            float otherY = other.Y + other.Height / 2;
                            float dx = otherX - centerX;
                            float dy = otherY - centerY;
                            float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                            if (dist <= _player.ChainLightningRadius)
                                chainTargets.Add(other);
                        }
                        foreach (var target in chainTargets)
                        {
                            int chainDamage = (int)(damage * _player.ChainLightningDamagePercent);
                            target.TakeDamage(chainDamage);
                            target.StartDamageFlash();
                        }
                    }// end AI-generated
                    
                    if (_player.PiercingEnabled)
                    {
                        b.PierceHits++;
                        if (b.PierceHits >= 5)
                        {
                            bulletAlive = false;
                            break;
                        }
                    }
                    else
                    {
                        bulletAlive = false;
                        break;
                    }
                }
            }
            
            if (hitOccurred && !bulletAlive)
                b.IsAlive = false;
        }
        _bullets.RemoveAll(b => !b.IsAlive);
        
        for (int j = _enemies.Count - 1; j >= 0; j--)
        {
            var e = _enemies[j];
            if (!e.IsAlive)
            {
                int xpValue = GetEnemyXPValue(e);
                SpawnXPDrop(e.X, e.Y, xpValue);
                SpawnHealthDrop(e.X, e.Y);
                _score += 10;
                _totalEnemiesDefeated++;
                _totalDamageDealt += 25;
                _enemies.RemoveAt(j);
                _waveKilledCount++;
            }
        }
        
        foreach (var b in _mageBullets)
        {
            if (RectsIntersect(b.GetBounds(), _player.GetBounds()))
            {
                if (!IsInvincible)
                {
                    _player.TakeDamage(15);
                    _invincibleTimer = 0.3f;
                    if (_player.Health <= 0 && !_gameOverMenuActive)
                    {
                        _gameOver = true;
                        _gameOverMenuActive = true;
                        
                        _gameStats = new GameStats();
                        _gameStats.LevelAtDeath = _player.Level;
                        _gameStats.WavesCompleted = _waveManager.CompletedWaves;
                        _gameStats.EnemiesDefeated = _totalEnemiesDefeated;
                        _gameStats.TotalDamageDealt = _totalDamageDealt;
                        _gameStats.TotalXPCollected = _totalXPCollected;
                        _gameStats.TimeElapsedSeconds = (float)(DateTime.Now - _gameStartTime).TotalSeconds;
                        _gameStats.FinalScore = _score;
                        _gameStats.ComputeRank();
                        
                        _highScoreManager.TrySetNewHighScore(_score);
                        _gameStats.HighScore = _highScoreManager.CurrentHighScore;
                        _gameStats.IsNewHighScore = _highScoreManager.IsNewHighScore;
                        
                        _resultsMenu.Show(_gameStats, _camera.ViewWidth, _camera.ViewHeight);
                        _highScoreManager.ResetNewHighScoreFlag();
                        return;
                    }
                }
                b.IsAlive = false;
            }
        }
        _mageBullets.RemoveAll(b => !b.IsAlive);
        
        foreach (var b in _bringerBullets)
        {
            if (RectsIntersect(b.GetBounds(), _player.GetBounds()))
            {
                if (!IsInvincible)
                {
                    _player.TakeDamage(30);
                    _invincibleTimer = 0.5f;
                    if (_player.Health <= 0 && !_gameOverMenuActive)
                    {
                        _gameOver = true;
                        _gameOverMenuActive = true;
                        
                        _gameStats = new GameStats();
                        _gameStats.LevelAtDeath = _player.Level;
                        _gameStats.WavesCompleted = _waveManager.CompletedWaves;
                        _gameStats.EnemiesDefeated = _totalEnemiesDefeated;
                        _gameStats.TotalDamageDealt = _totalDamageDealt;
                        _gameStats.TotalXPCollected = _totalXPCollected;
                        _gameStats.TimeElapsedSeconds = (float)(DateTime.Now - _gameStartTime).TotalSeconds;
                        _gameStats.FinalScore = _score;
                        _gameStats.ComputeRank();
                        
                        _highScoreManager.TrySetNewHighScore(_score);
                        _gameStats.HighScore = _highScoreManager.CurrentHighScore;
                        _gameStats.IsNewHighScore = _highScoreManager.IsNewHighScore;
                        
                        _resultsMenu.Show(_gameStats, _camera.ViewWidth, _camera.ViewHeight);
                        _highScoreManager.ResetNewHighScoreFlag();
                        return;
                    }
                }
                b.IsAlive = false;
            }
        }
        _bringerBullets.RemoveAll(b => !b.IsAlive);
        
        foreach (var b in _necromancerBullets)
        {
            if (RectsIntersect(b.GetBounds(), _player.GetBounds()))
            {
                if (!IsInvincible)
                {
                    _player.TakeDamage(40);
                    _invincibleTimer = 0.5f;
                    if (_player.Health <= 0 && !_gameOverMenuActive)
                    {
                        _gameOver = true;
                        _gameOverMenuActive = true;
                        
                        _gameStats = new GameStats();
                        _gameStats.LevelAtDeath = _player.Level;
                        _gameStats.WavesCompleted = _waveManager.CompletedWaves;
                        _gameStats.EnemiesDefeated = _totalEnemiesDefeated;
                        _gameStats.TotalDamageDealt = _totalDamageDealt;
                        _gameStats.TotalXPCollected = _totalXPCollected;
                        _gameStats.TimeElapsedSeconds = (float)(DateTime.Now - _gameStartTime).TotalSeconds;
                        _gameStats.FinalScore = _score;
                        _gameStats.ComputeRank();
                        
                        _highScoreManager.TrySetNewHighScore(_score);
                        _gameStats.HighScore = _highScoreManager.CurrentHighScore;
                        _gameStats.IsNewHighScore = _highScoreManager.IsNewHighScore;
                        
                        _resultsMenu.Show(_gameStats, _camera.ViewWidth, _camera.ViewHeight);
                        _highScoreManager.ResetNewHighScoreFlag();
                        return;
                    }
                }
                b.IsAlive = false;
            }
        }
        _necromancerBullets.RemoveAll(b => !b.IsAlive);
        
        float playerRadius = 20f;
        float enemyRadius = 14f;
        float collisionRange = playerRadius + enemyRadius;
        foreach (var e in _enemies)
        {
            float enemyCenterX = e.X + e.Width / 2;
            float enemyCenterY = e.Y + e.Height / 2;
            float dx = playerCenterX - enemyCenterX;
            float dy = playerCenterY - enemyCenterY;
            float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
            if (dist < collisionRange)
            {
                if (!IsInvincible)
                {
                    _player.TakeDamage(10);
                    _invincibleTimer = 0.5f;
                    if (_player.Health <= 0 && !_gameOverMenuActive)
                    {
                        _gameOver = true;
                        _gameOverMenuActive = true;
                        
                        _gameStats = new GameStats();
                        _gameStats.LevelAtDeath = _player.Level;
                        _gameStats.WavesCompleted = _waveManager.CompletedWaves;
                        _gameStats.EnemiesDefeated = _totalEnemiesDefeated;
                        _gameStats.TotalDamageDealt = _totalDamageDealt;
                        _gameStats.TotalXPCollected = _totalXPCollected;
                        _gameStats.TimeElapsedSeconds = (float)(DateTime.Now - _gameStartTime).TotalSeconds;
                        _gameStats.FinalScore = _score;
                        _gameStats.ComputeRank();
                        
                        _highScoreManager.TrySetNewHighScore(_score);
                        _gameStats.HighScore = _highScoreManager.CurrentHighScore;
                        _gameStats.IsNewHighScore = _highScoreManager.IsNewHighScore;
                        
                        _resultsMenu.Show(_gameStats, _camera.ViewWidth, _camera.ViewHeight);
                        _highScoreManager.ResetNewHighScoreFlag();
                        return;
                    }
                }
                break;
            }
        }
        
        List<DropItem> dropsToRemove = new List<DropItem>();
        foreach (var drop in _drops)
        {
            drop.Update(dt);
            float dropCenterX = drop.X + drop.Width / 2;
            float dropCenterY = drop.Y + drop.Height / 2;
            float dx = playerCenterX - dropCenterX;
            float dy = playerCenterY - dropCenterY;
            float dist = (float)System.Math.Sqrt(dx * dx + dy * dy);
            if (dist < _player.CurrentPickupRange)
            {
                drop.ApplyEffect(_player);
                if (drop is XPDrop xpDrop)
                    _totalXPCollected += xpDrop.GetXPAmount();
                dropsToRemove.Add(drop);
            }
        }
        foreach (var drop in dropsToRemove)
            _drops.Remove(drop);
        
        _waveManager.Update(dt, _enemies, (enemyType) => SpawnEnemyByType(enemyType));
        if (_waveJustCompleted)
        {
            _waveJustCompleted = false;
            _waveManager.NextWave();
            _waveKilledCount = 0;
        }
        
        _remainingEnemiesText.UpdateText($"Killed: {_waveKilledCount} / {_waveManager.TotalEnemiesInCurrentWave}");
        _levelText.UpdateText($"Lv.{_player.Level} XP:{_player.CurrentXP}/{_player.XPToNextLevel}");
        _waveNumberText.UpdateText($"Wave: {_waveManager.CurrentWaveNumber}");
        _playerStats.Update(_player);
    }
    
    private bool RectsIntersect(Rectangle r1, Rectangle r2)
    {
        return r1.X < r2.X + r2.Width &&
               r1.X + r1.Width > r2.X &&
               r1.Y < r2.Y + r2.Height &&
               r1.Y + r1.Height > r2.Y;
    }
    
    private int GetEnemyXPValue(Enemy e) => e switch
    {
        Zombie z => z.XPValue,
        NormalSkeleton s => s.XPValue,
        Mage m => m.XPValue,
        BringerOfDeath b => b.XPValue,
        Necromancer n => n.XPValue,
        _ => 10
    };
    
    public IEnumerable<RenderInfo> GetAllRenderables()
    {
        var list = new List<RenderInfo>();
        
        var visibleEnemies = _enemies.Where(e => _camera.IsVisible(e.X, e.Y, 32, 32)).ToList();
        var sortedEnemies = visibleEnemies.OrderBy(e => e.Y).ToList();
        foreach (var e in sortedEnemies)
        {
            var (screenX, screenY) = _camera.WorldToScreen(e.X, e.Y);
            int texId = e.GetCurrentTextureId();
            if (texId == -1) continue;
            
            int srcW = 32, srcH = 32;
            int dstW = e.Width;
            int dstH = e.Height;
            
            var renderInfo = new RenderInfo
            {
                TextureId = texId,
                SrcX = 0, SrcY = 0,
                DstX = screenX, DstY = screenY,
                DstW = dstW, DstH = dstH
            };
            
            int realW = 0, realH = 0;
            switch (e)
            {// AI-generated
                case Mage mage:
                    if (_renderer.TryGetTextureSize(texId, out realW, out realH))
                    {
                        renderInfo.SrcW = realW;
                        renderInfo.SrcH = realH;
                    }
                    renderInfo.DstW = 256;
                    renderInfo.DstH = 256;
                    renderInfo.FlipHorizontal = mage.FlipHorizontal;
                    break;
                case BringerOfDeath bringer:
                    if (_renderer.TryGetTextureSize(texId, out realW, out realH))
                    {
                        renderInfo.SrcW = realW;
                        renderInfo.SrcH = realH;
                    }
                    renderInfo.DstW = 70;
                    renderInfo.DstH = 93;
                    renderInfo.FlipHorizontal = bringer.FlipHorizontal;
                    break;
                case Necromancer necro:
                    if (_renderer.TryGetTextureSize(texId, out realW, out realH))
                    {
                        renderInfo.SrcW = realW;
                        renderInfo.SrcH = realH;
                    }
                    renderInfo.DstW = 42;
                    renderInfo.DstH = 73;
                    renderInfo.FlipHorizontal = necro.FlipHorizontal;
                    break;// end AI-generated
                default:
                    renderInfo.SrcW = srcW;
                    renderInfo.SrcH = srcH;
                    break;
            }

            if (e.IsFlashing)
            {
                renderInfo.ColorModR = 120;
                renderInfo.ColorModG = 120;
                renderInfo.ColorModB = 120;
            }
            else
            {
                renderInfo.ColorModR = 255;
                renderInfo.ColorModG = 255;
                renderInfo.ColorModB = 255;
            }
            
            list.Add(renderInfo);
        }
        
        if (_player.Health > 0)
        {
            var (screenX, screenY) = _camera.WorldToScreen(_player.X, _player.Y);
            int playerTexId = _player.GetCurrentTextureId();
            var renderInfo = new RenderInfo
            {
                TextureId = playerTexId != -1 ? playerTexId : _textureId,
                SrcX = 0, SrcY = 0,
                DstX = screenX, DstY = screenY,
                DstW = 64, DstH = 64,
                Rotation = 0
            };
            if (playerTexId != -1)
            {
                renderInfo.SrcW = 64;
                renderInfo.SrcH = 64;
            }
            else
            {
                int cellW = _texInfo.Width / 10;
                int cellH = _texInfo.Height / 10;
                if (cellW == 0) cellW = 32;
                if (cellH == 0) cellH = 32;
                renderInfo.SrcW = cellW;
                renderInfo.SrcH = cellH;
            }
            
            if (_invincibleTimer > 0f)
            {
                bool darkPhase = (_blinkTimer < BlinkInterval / 2);
                if (darkPhase)
                {
                    renderInfo.ColorModR = 180;
                    renderInfo.ColorModG = 80;
                    renderInfo.ColorModB = 80;
                }
                else
                {
                    renderInfo.ColorModR = 255;
                    renderInfo.ColorModG = 255;
                    renderInfo.ColorModB = 255;
                }
            }
            else
            {
                renderInfo.ColorModR = 255;
                renderInfo.ColorModG = 255;
                renderInfo.ColorModB = 255;
            }
            list.Add(renderInfo);
        }
        
        foreach (var b in _bullets)
        {
            if (_camera.IsVisible(b.X, b.Y, 6, 6))
            {
                var (screenX, screenY) = _camera.WorldToScreen(b.X, b.Y);
                int texId = b.GetCurrentTextureId();
                list.Add(new RenderInfo
                {
                    TextureId = texId != -1 ? texId : _textureId,
                    SrcX = 0, SrcY = 0, SrcW = 16, SrcH = 16,
                    DstX = screenX, DstY = screenY, DstW = 16, DstH = 16,
                    Rotation = b.GetRotation()
                });
            }
        }
        
        foreach (var b in _mageBullets)
        {
            if (_camera.IsVisible(b.X, b.Y, 16, 16))
            {
                var (screenX, screenY) = _camera.WorldToScreen(b.X, b.Y);
                int texId = b.GetCurrentTextureId();
                list.Add(new RenderInfo
                {
                    TextureId = texId != -1 ? texId : _textureId,
                    SrcX = 0, SrcY = 0, SrcW = 16, SrcH = 16,
                    DstX = screenX, DstY = screenY, DstW = 16, DstH = 16,
                    Rotation = b.GetRotation()
                });
            }
        }
        
        foreach (var b in _bringerBullets)
        {
            if (_camera.IsVisible(b.X, b.Y, 40, 25))
            {
                var (screenX, screenY) = _camera.WorldToScreen(b.X, b.Y);
                int texId = b.GetCurrentTextureId();
                list.Add(new RenderInfo
                {
                    TextureId = texId != -1 ? texId : _textureId,
                    SrcX = 0, SrcY = 0, SrcW = 40, SrcH = 25,
                    DstX = screenX, DstY = screenY, DstW = 40, DstH = 25,
                    Rotation = b.GetRotation()
                });
            }
        }
        
        foreach (var b in _necromancerBullets)
        {
            if (_camera.IsVisible(b.X, b.Y, 8, 18))
            {
                var (screenX, screenY) = _camera.WorldToScreen(b.X, b.Y);
                int texId = b.GetCurrentTextureId();
                list.Add(new RenderInfo
                {
                    TextureId = texId != -1 ? texId : _textureId,
                    SrcX = 0, SrcY = 0, SrcW = 8, SrcH = 18,
                    DstX = screenX, DstY = screenY, DstW = 8, DstH = 18,
                    Rotation = b.GetRotation()
                });
            }
        }
        
        foreach (var drop in _drops)
        {
            if (_camera.IsVisible(drop.X, drop.Y, drop.Width, drop.Height))
            {
                var (screenX, screenY) = _camera.WorldToScreen(drop.X, drop.Y);
                int texId = (drop.Animation != null && drop.Animation.GetCurrentFrame() != -1) 
                            ? drop.Animation.GetCurrentFrame() : drop.TextureId;
                list.Add(new RenderInfo
                {
                    TextureId = texId,
                    SrcX = 0, SrcY = 0,
                    SrcW = drop.TexWidth, SrcH = drop.TexHeight,
                    DstX = screenX, DstY = screenY,
                    DstW = drop.Width, DstH = drop.Height,
                    Rotation = 0
                });
            }
        }
        
        return list;
    }
    
    public void DrawUpgradeMenu(GameRenderer renderer)
    {
        if (_isLevelingUp)
            _upgradeMenu.Draw(renderer);
    }
    
    public void DrawSettingsMenu(GameRenderer renderer)
    {
        _settingsMenu.Draw(renderer);
    }
    
    public void DrawResultsMenu(GameRenderer renderer)
    {
        if (_resultsMenu != null)
            _resultsMenu.Draw(renderer);
    }
    
    public void RestartGame()
    {
        _gameOver = false;
        _gameOverMenuActive = false;
        _resultsMenu.Hide();
        
        _score = 0;
        _totalEnemiesDefeated = 0;
        _totalDamageDealt = 0;
        _totalXPCollected = 0;
        _waveKilledCount = 0;
        _gameStartTime = DateTime.Now;
        
        _waveManager = new WaveManager();
        _waveManager.OnWaveComplete += (msg) => { _waveJustCompleted = true; };
        _waveManager.StartFirstWave();
        
        _player = new Player { X = WorldWidth / 2, Y = WorldHeight / 2 };
        _player.OnLevelUp += OnLevelUp;
        if (_playerAnimationsLoaded)
            _player.InitializeAnimations(_playerRight, _playerRightDown, _playerDown,
                                         _playerLeftDown, _playerLeft, _playerLeftUp,
                                         _playerUp, _playerRightUp);
        _enemies.Clear();
        _bullets.Clear();
        _mageBullets.Clear();
        _bringerBullets.Clear();
        _necromancerBullets.Clear();
        _drops.Clear();
        _invincibleTimer = 0f;
        _isLevelingUp = false;
    }
    
    public void ResetGame()
    {
        RestartGame();
    }
    
    public string GetStatus() =>
        _gameOver ? $"X-GEN - GAME OVER! Score: {_score}" :
        $"X-GEN - HP:{_player.Health} Score:{_score} Wave:{_waveManager.CurrentWaveNumber} Lv:{_player.Level} Enemies:{_enemies.Count}";
}