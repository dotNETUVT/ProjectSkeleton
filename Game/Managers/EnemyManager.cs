using TheAdventure.Game.Entities;

namespace TheAdventure.Game.Managers;

/// <summary>Spawns and manages both Bat and SwiftBat enemies in escalating waves.</summary>
public sealed class EnemyManager
{
    private readonly EntityManager<Bat>      _bats      = new();
    private readonly EntityManager<SwiftBat> _swiftBats = new();
    private readonly Random _random = new();
    private float _batSpawnTimer;
    private float _swiftBatSpawnTimer;

    public IReadOnlyList<Bat>      Bats      => _bats.All;
    public IReadOnlyList<SwiftBat> SwiftBats => _swiftBats.All;
    public int TotalKills { get; private set; }

    public void Update(float deltaSeconds, float elapsedSeconds, float playerX)
    {
        foreach (var bat in _bats.All)      bat.SetTargetX(playerX);
        foreach (var bat in _swiftBats.All) bat.SetTargetX(playerX);

        // Count kills before EntityManager removes dead entities
        TotalKills += _bats.All.Count(b => b.IsDead);
        TotalKills += _swiftBats.All.Count(b => b.IsDead);

        _bats.Update(deltaSeconds);
        _swiftBats.Update(deltaSeconds);

        // Regular bat waves
        _batSpawnTimer += deltaSeconds;
        if (_batSpawnTimer >= GameConfig.BatSpawnInterval)
        {
            _batSpawnTimer = 0f;
            int count   = 1 + (int)(elapsedSeconds / 20f);
            float speed = 1f + elapsedSeconds / 60f;
            for (int i = 0; i < count; i++)
            {
                float x = _random.Next(0, GameConfig.ScreenWidth - GameConfig.BatWidth);
                _bats.Add(new Bat(x, speed));
            }
        }

        // Swift bats start spawning after 10 seconds
        if (elapsedSeconds >= GameConfig.SwiftBatSpawnInterval)
        {
            _swiftBatSpawnTimer += deltaSeconds;
            if (_swiftBatSpawnTimer >= GameConfig.SwiftBatSpawnInterval)
            {
                _swiftBatSpawnTimer = 0f;
                float x = _random.Next(0, GameConfig.ScreenWidth - GameConfig.SwiftBatWidth);
                _swiftBats.Add(new SwiftBat(x));
            }
        }
    }

    public void Reset()
    {
        _bats.Clear();
        _swiftBats.Clear();
        _batSpawnTimer = _swiftBatSpawnTimer = 0f;
        TotalKills = 0;
    }
}
