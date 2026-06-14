namespace TheAdventure;

public sealed class ChickenCadetsGame
{
    private const int Width = 800;
    private const int Height = 800;
    private const double ShotCooldownSeconds = 0.24;

    private readonly Random _random = new();
    private readonly List<IEntity> _entities = [];
    private readonly List<Enemy> _enemies = [];
    private readonly List<Bullet> _bullets = [];
    private readonly List<Egg> _eggs = [];
    private readonly List<PowerUp> _powerUps = [];
    private readonly Player _player = new(Width / 2.0 - 24, Height - 78);
    private readonly GameAudio _audio;

    private double _shotCooldown;
    private double _enemyDirection = 1;
    private double _eggTimer;
    private double _waveTimer;

    public ChickenCadetsGame(int highScore, GameAudio audio)
    {
        _audio = audio;
        HighScore = highScore;
        ResetRun(GameMode.Ready);
    }

    public int Score { get; private set; }

    public int HighScore { get; private set; }

    public int Level { get; private set; } = 1;

    public GameMode Mode { get; private set; }

    public void Update(double deltaSeconds, PlayerInput input)
    {
        if (Mode == GameMode.Ready)
        {
            if (input.StartPressed)
            {
                StartRun();
            }

            return;
        }

        if (input.RestartPressed && Mode is GameMode.GameOver or GameMode.Victory)
        {
            StartRun();
            return;
        }

        if (Mode != GameMode.Playing)
        {
            return;
        }

        _shotCooldown = Math.Max(0, _shotCooldown - deltaSeconds);
        _waveTimer += deltaSeconds;
        _player.Move(input.HorizontalAxis, deltaSeconds, Width);

        if (input.ShootHeld && _shotCooldown <= 0)
        {
            Shoot();
            _shotCooldown = ShotCooldownSeconds;
        }

        MoveEnemies(deltaSeconds);
        DropEggs(deltaSeconds);

        foreach (var entity in _entities.Concat<IEntity>(_bullets).Concat(_eggs).Concat(_powerUps))
        {
            entity.Update(deltaSeconds);
        }

        HandleCollisions();
        RemoveDeadEntities();

        if (_enemies.Count == 0)
        {
            AdvanceLevel();
        }
    }

    public void Render(GamePainter painter)
    {
        painter.Clear(8, 12, 25);
        painter.DrawStarField();

        foreach (var entity in _entities.Concat<IEntity>(_bullets).Concat(_eggs).Concat(_powerUps).OrderBy(entity => entity.Layer))
        {
            entity.Render(painter);
        }

        painter.DrawScorePanel(Score, HighScore, Level, _player.Lives);

        if (Mode == GameMode.Ready)
        {
            painter.DrawStartScreen(HighScore);
        }
        else if (Mode == GameMode.GameOver)
        {
            painter.DrawCenteredBanner(220, 46, 43, 43);
            painter.DrawMessageDigits(Score, "GAME OVER  SCORE");
        }
        else if (Mode == GameMode.Victory)
        {
            painter.DrawCenteredBanner(54, 160, 91, 43);
            painter.DrawMessageDigits(Score, "VICTORY  SCORE");
        }
    }

    private void StartRun()
    {
        ResetRun(GameMode.Playing);
    }

    private void ResetRun(GameMode mode)
    {
        Score = 0;
        Level = 1;
        Mode = mode;
        _player.Reset(Width / 2.0 - 24, Height - 78);
        LoadLevel(Level);
    }

    private void LoadLevel(int level)
    {
        _entities.Clear();
        _enemies.Clear();
        _bullets.Clear();
        _eggs.Clear();
        _powerUps.Clear();
        _enemyDirection = 1;
        _eggTimer = 1.0;
        _waveTimer = 0;

        _entities.Add(_player);

        switch (level)
        {
            case 1:
                LoadWavePattern(level);
                break;
            case 2:
                LoadChevronPattern(level);
                break;
            default:
                LoadDiamondPattern(level);
                break;
        }

        AssignRandomDrops();
    }

    private void LoadWavePattern(int level)
    {
        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 7; column++)
            {
                var x = 106 + column * 86 + (row % 2) * 28;
                var y = 132 + row * 66 + Math.Sin((column + row) * 0.9) * 12;
                AddEnemy(x, y, level);
            }
        }
    }

    private void LoadChevronPattern(int level)
    {
        for (var row = 0; row < 5; row++)
        {
            var count = 5 + row;
            var startX = Width / 2.0 - ((count - 1) * 64 + 48) / 2.0;
            for (var column = 0; column < count; column++)
            {
                var distanceFromCenter = Math.Abs(column - (count - 1) / 2.0);
                var y = 124 + row * 50 + distanceFromCenter * 14;
                AddEnemy(startX + column * 64, y, level);
            }
        }
    }

    private void LoadDiamondPattern(int level)
    {
        int[] rowCounts = [5, 7, 9, 9, 7, 5];
        for (var row = 0; row < rowCounts.Length; row++)
        {
            var count = rowCounts[row];
            var startX = Width / 2.0 - ((count - 1) * 62 + 48) / 2.0;
            for (var column = 0; column < count; column++)
            {
                var yOffset = column % 2 == 0 ? 0 : 10;
                AddEnemy(startX + column * 62, 124 + row * 48 + yOffset, level);
            }
        }
    }

    private void AddEnemy(double x, double y, int level)
    {
        var enemy = new Enemy(x, y, level);
        _enemies.Add(enemy);
        _entities.Add(enemy);
    }

    private void AssignRandomDrops()
    {
        var dropCount = Math.Min(_enemies.Count, _random.Next(1, 3));
        foreach (var enemy in _enemies.OrderBy(_ => _random.Next()).Take(dropCount))
        {
            enemy.Drop = _random.Next(2) == 0 ? PickupType.Life : PickupType.SpreadShot;
        }
    }

    private void Shoot()
    {
        if (_player.BulletCount == 1)
        {
            _bullets.Add(new Bullet(_player.X + _player.Width / 2.0 - 4, _player.Y - 14));
            _audio.PlayShot();
            return;
        }

        var centerX = _player.X + _player.Width / 2.0 - 4;
        for (var i = 0; i < _player.BulletCount; i++)
        {
            var spreadIndex = i - (_player.BulletCount - 1) / 2.0;
            _bullets.Add(new Bullet(centerX + spreadIndex * 10, _player.Y - 14, spreadIndex * 75));
        }

        _audio.PlayShot();
    }

    private void MoveEnemies(double deltaSeconds)
    {
        var speed = 42 + Level * 14;
        var edgeReached = _enemies.Any(enemy =>
            enemy.X + _enemyDirection * speed * deltaSeconds < 18 ||
            enemy.X + enemy.Width + _enemyDirection * speed * deltaSeconds > Width - 18
        );

        if (edgeReached)
        {
            _enemyDirection *= -1;
            foreach (var enemy in _enemies)
            {
                enemy.Y += 22;
            }
        }

        foreach (var enemy in _enemies)
        {
            enemy.X += _enemyDirection * speed * deltaSeconds;
            if (enemy.Y + enemy.Height >= _player.Y)
            {
                EndRun(GameMode.GameOver);
            }
        }
    }

    private void DropEggs(double deltaSeconds)
    {
        _eggTimer -= deltaSeconds;
        if (_eggTimer > 0 || _enemies.Count == 0)
        {
            return;
        }

        var candidates = _enemies
            .GroupBy(enemy => Math.Round(enemy.X / 78))
            .Select(group => group.OrderByDescending(enemy => enemy.Y).First())
            .ToList();

        var shooter = candidates[_random.Next(candidates.Count)];
        _eggs.Add(new Egg(shooter.X + shooter.Width / 2.0 - 5, shooter.Y + shooter.Height));
        _eggTimer = Math.Max(0.35, 1.35 - Level * 0.25);
    }

    private void HandleCollisions()
    {
        foreach (var bullet in _bullets.Where(bullet => bullet.IsAlive))
        {
            var enemy = _enemies.FirstOrDefault(enemy => enemy.IsAlive && bullet.Bounds.Intersects(enemy.Bounds));
            if (enemy is null)
            {
                continue;
            }

            bullet.Kill();
            enemy.TakeHit();
            if (!enemy.IsAlive)
            {
                _audio.PlayChickenKill();
                Score += 100 * Level;
                if (enemy.Drop is { } drop)
                {
                    _powerUps.Add(new PowerUp(enemy.X + enemy.Width / 2.0 - 12, enemy.Y + enemy.Height / 2.0 - 12, drop));
                }
            }
        }

        foreach (var egg in _eggs.Where(egg => egg.IsAlive))
        {
            if (!egg.Bounds.Intersects(_player.Bounds))
            {
                continue;
            }

            egg.Kill();
            _player.LoseLife();
            if (_player.Lives <= 0)
            {
                EndRun(GameMode.GameOver);
            }
        }

        foreach (var powerUp in _powerUps.Where(powerUp => powerUp.IsAlive))
        {
            if (!powerUp.Bounds.Intersects(_player.Bounds))
            {
                continue;
            }

            powerUp.Kill();
            if (powerUp.Type == PickupType.Life)
            {
                _player.AddLife();
            }
            else
            {
                _player.AddBulletUpgrade();
            }
        }
    }

    private void RemoveDeadEntities()
    {
        _bullets.RemoveAll(bullet => !bullet.IsAlive || bullet.Y + bullet.Height < 0 || bullet.X + bullet.Width < 0 || bullet.X > Width);
        _eggs.RemoveAll(egg => !egg.IsAlive || egg.Y > Height);
        _powerUps.RemoveAll(powerUp => !powerUp.IsAlive || powerUp.Y > Height);
        _enemies.RemoveAll(enemy => !enemy.IsAlive);
        _entities.RemoveAll(entity => entity is Enemy enemy && !enemy.IsAlive);
    }

    private void AdvanceLevel()
    {
        Score += CalculateWaveBonus();
        if (Level == 3)
        {
            EndRun(GameMode.Victory);
            return;
        }

        Level++;
        LoadLevel(Level);
    }

    private int CalculateWaveBonus()
    {
        var maxBonus = 2600 * Level;
        var timePenalty = (int)Math.Round(_waveTimer * 70 * Level);
        return Math.Max(250 * Level, maxBonus - timePenalty);
    }

    private void EndRun(GameMode mode)
    {
        Mode = mode;
        HighScore = Math.Max(HighScore, Score);
    }
}

public enum GameMode
{
    Ready,
    Playing,
    GameOver,
    Victory
}
