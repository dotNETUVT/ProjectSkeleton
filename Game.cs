using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Silk.NET.SDL;

namespace TheAdventure;

public enum GameState
{
    Menu,
    Playing,
    UpgradeSelection,
    GameOver,
    Victory
}

public enum UpgradeType
{
    FireRate,
    Damage,
    Speed,
    MaxHealth
}

public class Game : IDisposable
{
    private readonly SdlContext _sdlContext;
    private readonly Sdl _sdl;
    private readonly unsafe Window* _window;
    private readonly unsafe Renderer* _renderer;

    private readonly InputManager _input = new();
    private GameState _state = GameState.Menu;

    private Player _player = new(400, 400);
    private readonly List<Enemy> _enemies = new();
    private readonly List<Bullet> _activeBullets = new();
    private readonly List<Particle> _activeParticles = new();
    private readonly List<XpShard> _activeShards = new();

    private readonly ObjectPool<Bullet> _bulletPool;
    private readonly ObjectPool<Particle> _particlePool;
    private readonly ObjectPool<XpShard> _shardPool;

    private double _spawnTimer = 0;
    private double _spawnInterval = 1.5;
    private double _gameTime = 0;
    private const double MaxGameTime = 180.0; // 3 minutes survival
    private int _score = 0;

    private GameStats _stats = new(0, 0, 0);
    private readonly List<UpgradeType> _offeredUpgrades = new();

    private bool _isDisposed = false;

    public unsafe Game()
    {
        _sdlContext = new SdlContext();
        _sdl = new Sdl(_sdlContext);

        var sdlInitResult = _sdl.Init(Sdl.InitVideo | Sdl.InitAudio | Sdl.InitEvents | Sdl.InitTimer);
        if (sdlInitResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        _window = (Window*)_sdl.CreateWindow(
            "Neon Survivor", Sdl.WindowposUndefined, Sdl.WindowposUndefined, 800, 800,
            (uint)WindowFlags.Resizable | (uint)WindowFlags.AllowHighdpi
        );

        if (_window == null)
        {
            throw new Exception("Failed to create window.");
        }

        _renderer = (Renderer*)_sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);
        if (_renderer == null)
        {
            throw new Exception("Failed to create renderer.");
        }

        _sdl.RenderSetVSync(_renderer, 1);

        // Initialize Pools
        _bulletPool = new ObjectPool<Bullet>(() => new Bullet(), b => b.IsActive = false, 20);
        _particlePool = new ObjectPool<Particle>(() => new Particle(), p => p.IsActive = false, 100);
        _shardPool = new ObjectPool<XpShard>(() => new XpShard(), s => s.IsActive = false, 30);

        // Load stats asynchronously
        LoadStats();
    }

    private async void LoadStats()
    {
        _stats = await SaveManager.LoadStatsAsync();
    }

    private async void SaveStats()
    {
        int newHigh = Math.Max(_stats.HighScore, _score);
        int totalKills = _stats.LifetimeKills + (_score / 10);
        double totalTime = _stats.TotalPlayTime + _gameTime;
        _stats = new GameStats(newHigh, totalKills, totalTime);
        await SaveManager.SaveStatsAsync(_stats);
    }

    public unsafe void Run()
    {
        var timer = new Stopwatch();
        timer.Start();

        var ev = new Event();
        bool quit = false;

        while (!quit)
        {
            while (_sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                HandleEvent(ev);
            }

            double deltaTime = timer.Elapsed.TotalSeconds;
            timer.Restart();

            // Cap delta time to prevent massive jumps during lag/pauses
            if (deltaTime > 0.1)
            {
                deltaTime = 0.1;
            }

            Update(deltaTime);
            Render();
        }

        // Save stats on exit
        SaveStats();
    }

    private void HandleEvent(Event ev)
    {
        switch (ev.Type)
        {
            case (uint)EventType.Keydown:
                _input.UpdateKeyState((ushort)ev.Key.Keysym.Scancode, true);
                var key = (KeyCode)ev.Key.Keysym.Scancode;
                HandleKeyPress(key);
                break;

            case (uint)EventType.Keyup:
                _input.UpdateKeyState((ushort)ev.Key.Keysym.Scancode, false);
                break;

            case (uint)EventType.Mousemotion:
                _input.UpdateMousePosition(ev.Motion.X, ev.Motion.Y);
                break;

            case (uint)EventType.Mousebuttondown:
                _input.UpdateMouseButton(ev.Button.Button, true);
                break;

            case (uint)EventType.Mousebuttonup:
                _input.UpdateMouseButton(ev.Button.Button, false);
                break;
        }
    }

    private void HandleKeyPress(KeyCode key)
    {
        if (_state == GameState.Menu && key == KeyCode.Space)
        {
            StartNewGame();
        }
        else if (_state == GameState.UpgradeSelection)
        {
            if (key == KeyCode.One && _offeredUpgrades.Count > 0) ApplyUpgrade(_offeredUpgrades[0]);
            else if (key == KeyCode.Two && _offeredUpgrades.Count > 1) ApplyUpgrade(_offeredUpgrades[1]);
            else if (key == KeyCode.Three && _offeredUpgrades.Count > 2) ApplyUpgrade(_offeredUpgrades[2]);
        }
        else if ((_state == GameState.GameOver || _state == GameState.Victory) && key == KeyCode.Space)
        {
            _state = GameState.Menu;
        }
        else if (key == KeyCode.Escape)
        {
            // Exit game via Esc from Menu/GameOver/Victory
            if (_state == GameState.Menu || _state == GameState.GameOver || _state == GameState.Victory)
            {
                var quitEvent = new Event { Type = (uint)EventType.Quit };
                unsafe { _sdl.PushEvent(&quitEvent); }
            }
        }
    }

    private void StartNewGame()
    {
        _player = new Player(400, 400);
        _enemies.Clear();
        _activeBullets.Clear();
        _activeParticles.Clear();
        _activeShards.Clear();

        _score = 0;
        _gameTime = 0;
        _spawnTimer = 0;
        _spawnInterval = 1.5;
        _state = GameState.Playing;
    }

    private void ApplyUpgrade(UpgradeType upgrade)
    {
        // Demonstration of Pattern Matching / Switch expression
        switch (upgrade)
        {
            case UpgradeType.FireRate:
                _player.ShootCooldown = Math.Max(0.08, _player.ShootCooldown * 0.8);
                break;
            case UpgradeType.Damage:
                _player.Damage += 10;
                break;
            case UpgradeType.Speed:
                _player.Speed += 40f;
                break;
            case UpgradeType.MaxHealth:
                _player.MaxHp += 25;
                _player.Hp = _player.MaxHp;
                break;
        }

        _state = GameState.Playing;
    }

    private void GenerateUpgrades()
    {
        _offeredUpgrades.Clear();
        var allUpgrades = Enum.GetValues<UpgradeType>().ToList();
        
        // Randomly select 3 unique upgrades (demonstrating LINQ query sorting)
        var random = new Random();
        var selected = allUpgrades.OrderBy(_ => random.Next()).Take(3);
        _offeredUpgrades.AddRange(selected);
    }

    private void Update(double deltaTime)
    {
        if (_state != GameState.Playing)
        {
            // Still update particles for visual fluff on game over / victory
            for (int i = _activeParticles.Count - 1; i >= 0; i--)
            {
                var p = _activeParticles[i];
                p.Update(deltaTime);
                if (!p.IsActive)
                {
                    _activeParticles.RemoveAt(i);
                    _particlePool.Return(p);
                }
            }
            return;
        }

        _gameTime += deltaTime;

        // Check Victory Condition
        if (_gameTime >= MaxGameTime)
        {
            _state = GameState.Victory;
            SaveStats();
            return;
        }

        // Update player
        _player.Update(deltaTime);

        // Player Movement
        float dx = 0;
        float dy = 0;
        if (_input.IsKeyPressed(KeyCode.W) || _input.IsKeyPressed(KeyCode.Up)) dy -= 1;
        if (_input.IsKeyPressed(KeyCode.S) || _input.IsKeyPressed(KeyCode.Down)) dy += 1;
        if (_input.IsKeyPressed(KeyCode.A) || _input.IsKeyPressed(KeyCode.Left)) dx -= 1;
        if (_input.IsKeyPressed(KeyCode.D) || _input.IsKeyPressed(KeyCode.Right)) dx += 1;

        if (dx != 0 || dy != 0)
        {
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            _player.X += (dx / len) * _player.Speed * (float)deltaTime;
            _player.Y += (dy / len) * _player.Speed * (float)deltaTime;

            // Keep inside screen viewport
            _player.X = Math.Clamp(_player.X, 16f, 784f);
            _player.Y = Math.Clamp(_player.Y, 16f, 784f);
        }

        // Player shooting
        if (_input.IsMouseButtonPressed(MouseButton.Primary) && _player.CanShoot())
        {
            var bullet = _bulletPool.Get();
            bullet.Launch(_player.X, _player.Y, _input.MouseX, _input.MouseY, _player.Damage);
            _activeBullets.Add(bullet);

            // Small shoot flash particle
            SpawnParticles(_player.X, _player.Y, 3, 0, 255, 255);
        }

        // Spawning Enemies
        _spawnTimer += deltaTime;
        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0;
            SpawnEnemy();
            // Slowly decrease spawn interval as game goes on
            _spawnInterval = Math.Max(0.4, 1.5 - (_gameTime / 120.0));
        }

        // Update Bullets (NO ToList needed anymore)
        foreach (var b in _activeBullets)
        {
            b.Update(deltaTime);
        }

        // Update Enemies (NO ToList needed anymore)
        foreach (var enemy in _enemies)
        {
            enemy.MoveTowards(_player.X, _player.Y, deltaTime);

            // Player collision
            if (CheckCollision(_player, enemy))
            {
                _player.Hp -= enemy.Damage;
                enemy.TakeDamage(1000); // Instantly destroy enemy upon touching player
                SpawnParticles(enemy.X, enemy.Y, 15, enemy.R, enemy.G, enemy.B);

                if (_player.Hp <= 0)
                {
                    _player.Hp = 0;
                    _state = GameState.GameOver;
                    SaveStats();
                }
            }

            // Bullet collision
            foreach (var b in _activeBullets)
            {
                if (b.IsActive && CheckCollision(enemy, b))
                {
                    enemy.TakeDamage(b.Damage);
                    b.IsActive = false; // Bullets are absorbed
                    
                    // Hit feedback particles
                    SpawnParticles(enemy.X, enemy.Y, 5, enemy.R, enemy.G, enemy.B);

                    if (!enemy.IsActive)
                    {
                        // Enemy defeated
                        _score += 10;
                        
                        // Spawn XP drop
                        var shard = _shardPool.Get();
                        shard.Spawn(enemy.X, enemy.Y, enemy.XpValue);
                        _activeShards.Add(shard);

                        // Death explosion particles
                        SpawnParticles(enemy.X, enemy.Y, 12, enemy.R, enemy.G, enemy.B);
                        break;
                    }
                }
            }
        }

        // Update Shards (attract towards player, NO ToList needed)
        foreach (var shard in _activeShards)
        {
            shard.AttractTo(_player.X, _player.Y, deltaTime);

            // Check collision with player
            float dxS = _player.X - shard.X;
            float dyS = _player.Y - shard.Y;
            float distS = (float)Math.Sqrt(dxS * dxS + dyS * dyS);

            if (distS < 16f)
            {
                int oldLevel = _player.Level;
                _player.AddXp(shard.Value);
                shard.IsActive = false;

                // Check Level Up Condition
                if (_player.Level > oldLevel)
                {
                    _state = GameState.UpgradeSelection;
                    GenerateUpgrades();
                }
            }
        }

        // Update Particles (NO ToList needed)
        foreach (var p in _activeParticles)
        {
            p.Update(deltaTime);
        }

        // AI-generated
        // Remove inactive enemies using LINQ query to demonstrate functional style
        _enemies.RemoveAll(e => !e.IsActive);

        for (int i = _activeBullets.Count - 1; i >= 0; i--)
        {
            var b = _activeBullets[i];
            if (!b.IsActive)
            {
                _activeBullets.RemoveAt(i);
                _bulletPool.Return(b); 
            }
        }

        for (int i = _activeParticles.Count - 1; i >= 0; i--)
        {
            var p = _activeParticles[i];
            if (!p.IsActive)
            {
                _activeParticles.RemoveAt(i);
                _particlePool.Return(p);
            }
        }

        for (int i = _activeShards.Count - 1; i >= 0; i--)
        {
            var s = _activeShards[i];
            if (!s.IsActive)
            {
                _activeShards.RemoveAt(i);
                _shardPool.Return(s);
            }
        }
        // end AI-generated
    }

    private void SpawnEnemy()
    {
        var random = new Random();
        float spawnX, spawnY;

        // Choose a random border side to spawn outside of screen bounds
        int side = random.Next(4);
        switch (side)
        {
            case 0: // Top
                spawnX = random.Next(800);
                spawnY = -20;
                break;
            case 1: // Bottom
                spawnX = random.Next(800);
                spawnY = 820;
                break;
            case 2: // Left
                spawnX = -20;
                spawnY = random.Next(800);
                break;
            default: // Right
                spawnX = 820;
                spawnY = random.Next(800);
                break;
        }

        // Choose enemy type based on weights
        int typeRoll = random.Next(100);
        Enemy enemy = typeRoll switch
        {
            < 50 => new TriangleEnemy(spawnX, spawnY),
            < 80 => new SquareEnemy(spawnX, spawnY),
            _ => new PentagramEnemy(spawnX, spawnY)
        };

        _enemies.Add(enemy);
    }

    // AI-generated
    private void SpawnParticles(float x, float y, int count, byte r, byte g, byte b)
    {
        var random = new Random();
        for (int i = 0; i < count; i++)
        {
            var p = _particlePool.Get();
            float angle = (float)(random.NextDouble() * Math.PI * 2);
            float speed = (float)(50 + random.NextDouble() * 150);
            float vx = (float)Math.Cos(angle) * speed;
            float vy = (float)Math.Sin(angle) * speed;
            double lifetime = 0.3 + random.NextDouble() * 0.4;

            p.Spawn(x, y, vx, vy, lifetime, r, g, b);
            _activeParticles.Add(p);
        }
    }
    // end AI-generated

    // AI-generated
    private bool CheckCollision(IEntity a, IEntity b)
    {
        float aw = a.Width / 2f;
        float ah = a.Height / 2f;
        float bw = b.Width / 2f;
        float bh = b.Height / 2f;

        return (a.X - aw < b.X + bw) &&
               (a.X + aw > b.X - bw) &&
               (a.Y - ah < b.Y + bh) &&
               (a.Y + ah > b.Y - bh);
    }
    // end AI-generated

    private unsafe void Render()
    {
        _sdl.SetRenderDrawColor(_renderer, 5, 5, 15, 255); // Rich dark blue backdrop
        _sdl.RenderClear(_renderer);

        // AI-generated
        // 1. Draw Geometric Grid Background (moves with player context to show motion)
        int gridGap = 50;
        int offsetX = ((int)_player.X) % gridGap;
        int offsetY = ((int)_player.Y) % gridGap;

        _sdl.SetRenderDrawColor(_renderer, 15, 15, 30, 255);
        for (int x = -offsetX; x < 800; x += gridGap)
        {
            _sdl.RenderDrawLine(_renderer, x, 0, x, 800);
        }
        for (int y = -offsetY; y < 800; y += gridGap)
        {
            _sdl.RenderDrawLine(_renderer, 0, y, 800, y);
        }
        // end AI-generated

        // 2. Draw Entities
        foreach (var shard in _activeShards)
        {
            shard.Render(_sdl, _renderer);
        }

        foreach (var bullet in _activeBullets)
        {
            bullet.Render(_sdl, _renderer);
        }

        foreach (var enemy in _enemies)
        {
            enemy.Render(_sdl, _renderer);
        }

        if (_state == GameState.Playing || _state == GameState.UpgradeSelection)
        {
            _player.Render(_sdl, _renderer);
        }

        foreach (var p in _activeParticles)
        {
            p.Render(_sdl, _renderer);
        }

        // 3. Render UI / Screens
        switch (_state)
        {
            case GameState.Menu:
                RenderMenu();
                break;
            case GameState.Playing:
                RenderUI();
                break;
            case GameState.UpgradeSelection:
                RenderUI();
                RenderUpgradeOverlay();
                break;
            case GameState.GameOver:
                RenderGameOver();
                break;
            case GameState.Victory:
                RenderVictory();
                break;
        }

        _sdl.RenderPresent(_renderer);
    }

    private int GetCenteredX(string text, int scale)
    {
        return (800 - text.Length * 4 * scale) / 2;
    }

    // AI-generated
    private unsafe void RenderMenu()
    {
        // Main Title (glowing cyber font look)
        for (int i = 0; i < 3; i++)
        {
            byte alpha = (byte)(255 - i * 80);
            VectorFont.DrawString(_sdl, _renderer, "NEON SURVIVOR", 150 - i, 250 - i, 6, 0, 255, 255, alpha);
        }

        VectorFont.DrawString(_sdl, _renderer, "PRESS SPACE TO START", GetCenteredX("PRESS SPACE TO START", 3), 420, 3, 255, 255, 255);
        VectorFont.DrawString(_sdl, _renderer, "WASD OR ARROWS TO MOVE - MOUSE CLICK TO SHOOT", GetCenteredX("WASD OR ARROWS TO MOVE - MOUSE CLICK TO SHOOT", 2), 480, 2, 150, 150, 150);

        // Stats Display
        string hs = $"HIGH SCORE: {_stats.HighScore}";
        string lk = $"LIFETIME KILLS: {_stats.LifetimeKills}";
        string pt = $"PLAY TIME: {(int)_stats.TotalPlayTime} SECONDS";

        VectorFont.DrawString(_sdl, _renderer, hs, GetCenteredX(hs, 2), 560, 2, 255, 200, 0);
        VectorFont.DrawString(_sdl, _renderer, lk, GetCenteredX(lk, 2), 600, 2, 200, 200, 200);
        VectorFont.DrawString(_sdl, _renderer, pt, GetCenteredX(pt, 2), 630, 2, 200, 200, 200);

        VectorFont.DrawString(_sdl, _renderer, "PRESS ESC TO QUIT", GetCenteredX("PRESS ESC TO QUIT", 2), 720, 2, 255, 50, 50);
    }
    // end AI-generated

    // AI-generated
    private unsafe void RenderUI()
    {
        // HUD Health Bar (Top Left)
        var healthBg = new Silk.NET.Maths.Rectangle<int>(20, 20, 200, 16);
        _sdl.SetRenderDrawColor(_renderer, 50, 0, 0, 255);
        _sdl.RenderFillRect(_renderer, &healthBg);

        int filledWidth = (int)((float)_player.Hp / _player.MaxHp * 200);
        var healthFill = new Silk.NET.Maths.Rectangle<int>(20, 20, filledWidth, 16);
        _sdl.SetRenderDrawColor(_renderer, 255, 50, 50, 255);
        _sdl.RenderFillRect(_renderer, &healthFill);

        _sdl.SetRenderDrawColor(_renderer, 255, 255, 255, 255);
        _sdl.RenderDrawRect(_renderer, &healthBg);

        string hpText = $"HP: {_player.Hp}/{_player.MaxHp}";
        VectorFont.DrawString(_sdl, _renderer, hpText, 25, 23, 1, 255, 255, 255);

        // HUD XP Bar (Bottom screen edge)
        var xpBg = new Silk.NET.Maths.Rectangle<int>(0, 785, 800, 15);
        _sdl.SetRenderDrawColor(_renderer, 15, 30, 15, 255);
        _sdl.RenderFillRect(_renderer, &xpBg);

        int xpFillWidth = (int)((float)_player.Xp / _player.XpNeeded * 800);
        var xpFill = new Silk.NET.Maths.Rectangle<int>(0, 785, xpFillWidth, 15);
        _sdl.SetRenderDrawColor(_renderer, 50, 255, 50, 255);
        _sdl.RenderFillRect(_renderer, &xpFill);

        // Score & Time Display (Top Right)
        string scoreText = $"SCORE: {_score}";
        string levelText = $"LEVEL: {_player.Level}";
        int timeLeft = (int)Math.Max(0, MaxGameTime - _gameTime);
        string timeText = $"TIME: {timeLeft / 60:D2}:{timeLeft % 60:D2}";

        VectorFont.DrawString(_sdl, _renderer, scoreText, 620, 20, 2, 255, 250, 0);
        VectorFont.DrawString(_sdl, _renderer, levelText, 620, 50, 2, 0, 255, 255);
        VectorFont.DrawString(_sdl, _renderer, timeText, 340, 20, 2, 255, 255, 255);
    }
    // end AI-generated

    // AI-generated
    private unsafe void RenderUpgradeOverlay()
    {
        // Dark translucent overlay back panel
        var panel = new Silk.NET.Maths.Rectangle<int>(150, 200, 500, 400);
        _sdl.SetRenderDrawColor(_renderer, 10, 10, 20, 230);
        _sdl.RenderFillRect(_renderer, &panel);

        _sdl.SetRenderDrawColor(_renderer, 0, 255, 255, 255);
        _sdl.RenderDrawRect(_renderer, &panel);

        VectorFont.DrawString(_sdl, _renderer, "LEVEL UP! SELECT UPGRADE", GetCenteredX("LEVEL UP! SELECT UPGRADE", 3), 230, 3, 0, 255, 255);

        for (int i = 0; i < _offeredUpgrades.Count; i++)
        {
            var u = _offeredUpgrades[i];
            string label = $"{i + 1}: ";
            string desc = u switch
            {
                UpgradeType.FireRate => "INCREASE FIRE RATE (+20 PERCENT SPEED)",
                UpgradeType.Damage => "INCREASE DAMAGE (+10 ATTACK POWER)",
                UpgradeType.Speed => "INCREASE MOVEMENT SPEED (+40 VELOCITY)",
                UpgradeType.MaxHealth => "UPGRADE MAX HEALTH (+25 MAX HP, HEAL)",
                _ => "UNKNOWN UPGRADE"
            };

            VectorFont.DrawString(_sdl, _renderer, label + desc, 170, 320 + i * 60, 2, 255, 255, 255);
        }

        VectorFont.DrawString(_sdl, _renderer, "PRESS 1, 2, OR 3 KEY TO CHOOSE", GetCenteredX("PRESS 1, 2, OR 3 KEY TO CHOOSE", 2), 530, 2, 150, 150, 150);
    }
    // end AI-generated

    // AI-generated
    private unsafe void RenderGameOver()
    {
        for (int i = 0; i < 3; i++)
        {
            byte alpha = (byte)(255 - i * 80);
            VectorFont.DrawString(_sdl, _renderer, "GAME OVER", 230 - i, 250 - i, 8, 255, 50, 50, alpha);
        }

        string finalScore = $"FINAL SCORE: {_score}";
        VectorFont.DrawString(_sdl, _renderer, finalScore, GetCenteredX(finalScore, 3), 400, 3, 255, 200, 0);

        VectorFont.DrawString(_sdl, _renderer, "PRESS SPACE FOR MAIN MENU", GetCenteredX("PRESS SPACE FOR MAIN MENU", 3), 500, 3, 255, 255, 255);
    }
    // endAI-generated
    
    // AI-generated
    private unsafe void RenderVictory()
    {
        for (int i = 0; i < 3; i++)
        {
            byte alpha = (byte)(255 - i * 80);
            VectorFont.DrawString(_sdl, _renderer, "VICTORY!", 240 - i, 250 - i, 8, 50, 255, 50, alpha);
        }

        string finalScore = $"FINAL SCORE: {_score}";
        VectorFont.DrawString(_sdl, _renderer, finalScore, GetCenteredX(finalScore, 3), 400, 3, 255, 200, 0);

        string survivalText = "YOU SURVIVED THE GEOMETRIC WAVES!";
        VectorFont.DrawString(_sdl, _renderer, survivalText, GetCenteredX(survivalText, 2), 450, 2, 200, 200, 200);
        VectorFont.DrawString(_sdl, _renderer, "PRESS SPACE FOR MAIN MENU", GetCenteredX("PRESS SPACE FOR MAIN MENU", 3), 530, 3, 255, 255, 255);
    }
    // end AI-generated

    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            if (disposing)
            {
                // Dispose managed state if any
            }

            unsafe
            {
                if (_renderer != null)
                {
                    _sdl.DestroyRenderer(_renderer);
                }
                if (_window != null)
                {
                    _sdl.DestroyWindow(_window);
                }
            }

            _sdl.Quit();
            _sdlContext.Dispose();

            _isDisposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~Game()
    {
        Dispose(false);
    }
}
