using TheAdventure.GameObjects;
using TheAdventure.GameObjects.Enemies;
using TheAdventure.Persistence;
using TheAdventure.World;
using TheAdventure.Models;

namespace TheAdventure;

public sealed class Engine
{
    private readonly GameConfig _config;
    private readonly GameRenderer _renderer;
    private readonly Input _input;
    private readonly Random _random;
    private readonly List<Pearl> _pearls;
    private readonly List<Enemy> _enemies;
    private readonly GameState _gameState;
    private readonly HighScoreStore _highScoreStore;
    private SpriteSheet? _sharkSpriteSheet;
    private SpriteSheet? _octopusSpriteSheet;
    private SpriteSheet? _mermaidSpriteSheet;
    private SpriteSheet? _pearlSpriteSheet;
    private SpriteSheet? _hudSpriteSheet;
    private SpriteSheet? _chestSpriteSheet;
    private HudRenderer? _hudRenderer;

    private DateTimeOffset _lastUpdate;
    private Mermaid? _mermaid;
    private SpawnGrid? _spawnGrid;
    private Chest? _chest;
    private int? _backgroundTextureId;
    private double _secondsSinceLastSharkSpawn;
    private double _secondsSinceLastOctopusSpawn;
    private bool _finalScoreHandled;

    public Engine(GameRenderer renderer, Input input)
    {
        _config = new GameConfig();
        _renderer = renderer;
        _input = input;
        _random = new Random();
        _pearls = new List<Pearl>();
        _enemies = new List<Enemy>();
        _highScoreStore = new HighScoreStore(Path.Combine("save", "highscore.txt"));
        _gameState = new GameState(_config.InitialLives, _highScoreStore.Load());
        _lastUpdate = DateTimeOffset.Now;
    }

    public void SetupWorld()
    {
        _renderer.SetWorldBounds(0, 0, _config.WorldWidth, _config.WorldHeight);

        _backgroundTextureId = _renderer.LoadTexture(Path.Combine("Assets", "Background.png"));

        Console.WriteLine(
            $"Background loaded: {_renderer.GetTextureWidth(_backgroundTextureId.Value)} x {_renderer.GetTextureHeight(_backgroundTextureId.Value)}"
        );

        _mermaidSpriteSheet = SpriteSheet.Load(_renderer, "Mermaid.json", "Assets");
        _chestSpriteSheet = SpriteSheet.Load(_renderer, "Chest.json", "Assets");
        _hudSpriteSheet = SpriteSheet.Load(_renderer, "Hud.json", "Assets");
        _hudRenderer = new HudRenderer(_hudSpriteSheet);

        if (_mermaidSpriteSheet == null)
        {
            throw new InvalidOperationException("Mermaid sprite sheet was not loaded.");
        }

        _mermaid = new Mermaid(
            _config.WorldWidth / 2 - _config.MermaidWidth / 2,
            20,
            _config.MermaidWidth,
            _config.MermaidHeight,
            _config.MermaidSpeed,
            _config.MermaidVisualSize,
            _mermaidSpriteSheet.CreateInstance()
        );

        _spawnGrid = new SpawnGrid(
            _config.WorldWidth,
            _config.PearlSpawnMinY,
            _config.WorldHeight - _config.PearlSpawnMaxBottomMargin,
            _config.LaneCount,
            _config.SpawnBandHeight
        );

        if (_chestSpriteSheet == null)
        {
            throw new InvalidOperationException("Chest sprite sheet was not loaded.");
        }

        _chest = new Chest(
            _config.WorldWidth / 2 - _config.LaneWidth / 2,
            _config.WorldHeight - 180,
            _config.LaneWidth,
            _config.LaneWidth,
            _chestSpriteSheet.CreateInstance()
        );

        
        _pearlSpriteSheet = SpriteSheet.Load(_renderer, "Pearl.json", "Assets");
        _pearlSpriteSheet.ActivateAnimation("Idle");
        _sharkSpriteSheet = SpriteSheet.Load(_renderer, "Shark.json", "Assets");
        _sharkSpriteSheet.ActivateAnimation("Swim");

        _octopusSpriteSheet = SpriteSheet.Load(_renderer, "Octopus.json", "Assets");

        Console.WriteLine($"Current high score: {_gameState.HighScore}");

        GeneratePearls();
    }

    private void RenderBackground()
    {
        if (_backgroundTextureId == null)
        {
            return;
        }

        var textureId = _backgroundTextureId.Value;

        _renderer.RenderTexture(
            textureId,
            0,
            0,
            _renderer.GetTextureWidth(textureId),
            _renderer.GetTextureHeight(textureId),
            0,
            0,
            _config.WorldWidth,
            _config.WorldHeight
        );
    }

    public void ProcessFrame()
    {
        if (_mermaid == null)
        {
            return;
        }

        if (_gameState.Status != GameStatus.Running)
        {
            HandleFinalScore();
            return;
        }

        var currentTime = DateTimeOffset.Now;
        var millisecondsSinceLastFrame = (currentTime - _lastUpdate).TotalMilliseconds;
        _lastUpdate = currentTime;

        _mermaid.Update(
            _input.IsLeftPressed(),
            _input.IsRightPressed(),
            _input.IsDownPressed(),
            millisecondsSinceLastFrame,
            _config.WorldWidth,
            _config.WorldHeight
        );

        SpawnSharks(millisecondsSinceLastFrame);
        SpawnOctopuses(millisecondsSinceLastFrame);
        UpdateEnemies(millisecondsSinceLastFrame);
        CollectPearls();
        CheckEnemyCollisions();
        CheckChestReached();
    }

    public void RenderFrame()
    {
        if (_mermaid == null)
        {
            return;
        }

        var mermaidHitbox = _mermaid.GetHitbox();
        _renderer.CameraLookAt(
            mermaidHitbox.X + mermaidHitbox.Width / 2,
            mermaidHitbox.Y + mermaidHitbox.Height / 2
        );

        _renderer.SetDrawColor(0, 0, 0, 255);
        _renderer.ClearScreen();

        RenderBackground();

        RenderPearls();
        _chest?.Render(_renderer);
        RenderEnemies();
        _mermaid.Render(_renderer);


        _hudRenderer?.Render(_renderer, _gameState);

        _renderer.PresentFrame();
    }

    private void GeneratePearls()
    {
        if (_spawnGrid == null || _pearlSpriteSheet == null)
        {
            return;
        }

        _pearls.Clear();

        var availableBands = Enumerable
            .Range(0, _spawnGrid.BandCount)
            .OrderBy(_ => _random.Next())
            .ToList();

        foreach (var bandIndex in availableBands)
        {
            if (_pearls.Count >= _config.PearlCount)
            {
                break;
            }

            var maxPearlsInBand = Math.Max(2, _config.LaneCount / 3);
            var pearlsInBand = _random.Next(1, maxPearlsInBand + 1);
            pearlsInBand = Math.Min(pearlsInBand, _config.PearlCount - _pearls.Count);

            var lanes = _spawnGrid.GetRandomDistinctLanes(pearlsInBand, _random);

            foreach (var laneIndex in lanes)
            {
                var centerX = _spawnGrid.GetLaneCenterX(laneIndex);
                var x = centerX - _config.PearlSize / 2;
                var y = _spawnGrid.GetRandomYInBand(bandIndex, _random);

                _pearls.Add(new Pearl(
                x,
                y,
                _config.PearlSize,
                _pearlSpriteSheet.CreateInstance()
            ));
            }
        }
    }

    private void SpawnSharks(double millisecondsSinceLastFrame)
    {
        if (_spawnGrid == null || _sharkSpriteSheet == null)
        {
            return;
        }

        _secondsSinceLastSharkSpawn += millisecondsSinceLastFrame / 1000.0;

        if (_secondsSinceLastSharkSpawn < _config.SharkSpawnIntervalSeconds)
        {
            return;
        }

        _secondsSinceLastSharkSpawn = 0;

        var lanes = _spawnGrid.GetRandomDistinctLanesThatFit(_config.SharksPerWave, _config.SharkWidth, _random);
        var cameraBottomWorldY = _renderer.ToWorldCoordinates(0, _renderer.ViewportHeight).Y;

        foreach (var lane in lanes)
        {
            var centerX = _spawnGrid.GetLaneCenterX(lane);
            var x = centerX - _config.SharkWidth / 2;
            var y = cameraBottomWorldY + _config.SharkSpawnOffsetBelowCamera;

            _enemies.Add(new Shark(x, y, _config.SharkWidth, _config.SharkHeight, _config.SharkSpeed, _sharkSpriteSheet));
        }
    }

    private void SpawnOctopuses(double millisecondsSinceLastFrame)
    {
        if (_spawnGrid == null || _octopusSpriteSheet == null)
        {
            return;
        }

        _secondsSinceLastOctopusSpawn += millisecondsSinceLastFrame / 1000.0;

        if (_secondsSinceLastOctopusSpawn < _config.OctopusSpawnIntervalSeconds)
        {
            return;
        }

        _secondsSinceLastOctopusSpawn = 0;

        var lanes = _spawnGrid.GetRandomDistinctLanesThatFit(
            _config.OctopusesPerWave,
            _config.OctopusExtendedWidth,
            _random
        );

        var cameraBottomWorldY = _renderer.ToWorldCoordinates(0, _renderer.ViewportHeight).Y;

        foreach (var lane in lanes)
        {
            var centerX = _spawnGrid.GetLaneCenterX(lane);
            var y = cameraBottomWorldY + _config.OctopusSpawnOffsetBelowCamera;

           _enemies.Add(new Octopus(
            centerX,
            y,
            _config.OctopusNormalWidth,
            _config.OctopusExtendedWidth,
            _config.OctopusHeight,
            _config.OctopusSpeed,
            _config.OctopusNormalDurationSeconds,
            _config.OctopusExtendedDurationSeconds,
            _octopusSpriteSheet.CreateInstance()
        ));
        }
    }

    private void UpdateEnemies(double millisecondsSinceLastFrame)
    {
        var cameraTopWorldY = _renderer.ToWorldCoordinates(0, 0).Y;

        foreach (var enemy in _enemies.Where(enemy => enemy.IsActive))
        {
            enemy.Update(millisecondsSinceLastFrame);

            if (enemy.IsAbove(cameraTopWorldY - _config.EnemyRemoveOffsetAboveCamera))
            {
                enemy.Deactivate();
            }
        }

        _enemies.RemoveAll(enemy => !enemy.IsActive);
    }

    private void CollectPearls()
    {
        if (_mermaid == null)
        {
            return;
        }

        var mermaidHitbox = _mermaid.GetHitbox();

        foreach (var pearl in _pearls.Where(pearl => !pearl.IsCollected))
        {
            if (!Intersects(mermaidHitbox, pearl.GetHitbox()))
            {
                continue;
            }

            pearl.Collect();
            _gameState.AddPearl();
            Console.WriteLine($"Pearls: {_gameState.Score} | Lives: {_gameState.Lives} | High score: {_gameState.HighScore}");
        }
    }

// AI-generated
    private void CheckEnemyCollisions()
    {
        if (_mermaid == null || _mermaid.IsInvulnerable)
        {
            return;
        }

        var mermaidHitbox = _mermaid.GetHitbox();

        foreach (var enemy in _enemies.Where(enemy => enemy.IsActive))
        {
            if (!Intersects(mermaidHitbox, enemy.GetHitbox()))
            {
                continue;
            }

            enemy.Deactivate();
            _gameState.LoseLife();
            _mermaid.StartInvulnerability(_config.InvulnerabilityDurationSeconds);

            Console.WriteLine($"Hit by enemy. Pearls: {_gameState.Score} | Lives left: {_gameState.Lives} | High score: {_gameState.HighScore}");

            if (_gameState.Status == GameStatus.Lost)
            {
                Console.WriteLine($"Game over. Final score: {_gameState.Score}");
            }

            break;
        }

        _enemies.RemoveAll(enemy => !enemy.IsActive);
    }
// end AI-generated
    private void CheckChestReached()
    {
        if (_mermaid == null || _chest == null)
        {
            return;
        }

        if (!Intersects(_mermaid.GetHitbox(), _chest.GetHitbox()))
        {
            return;
        }

        _chest.Open();
        _gameState.Win();

        Console.WriteLine($"You reached the chest. Final score: {_gameState.Score}");
    }

    private void HandleFinalScore()
    {
        if (_finalScoreHandled)
        {
            return;
        }

        if (_gameState.TryUpdateHighScore())
        {
            _highScoreStore.Save(_gameState.HighScore);
            Console.WriteLine($"New high score saved: {_gameState.HighScore}");
        }
        else
        {
            Console.WriteLine($"High score remains: {_gameState.HighScore}");
        }

        _finalScoreHandled = true;
    }

    private void RenderPearls()
    {
        foreach (var pearl in _pearls.Where(pearl => !pearl.IsCollected))
        {
            pearl.Render(_renderer);
        }
    }

    private void RenderEnemies()
    {
        foreach (var enemy in _enemies.Where(enemy => enemy.IsActive))
        {
            enemy.Render(_renderer);
        }
    }

    private void RenderDepthGuideLines()
    {
        _renderer.SetDrawColor(40, 120, 180, 255);

        for (var y = 0; y <= _config.WorldHeight; y += 400)
        {
            _renderer.DrawWorldLine(0, y, _config.WorldWidth, y);
        }
    }

    private static bool Intersects(
        (int X, int Y, int Width, int Height) first,
        (int X, int Y, int Width, int Height) second)
    {
        return first.X < second.X + second.Width &&
               first.X + first.Width > second.X &&
               first.Y < second.Y + second.Height &&
               first.Y + first.Height > second.Y;
    }
}