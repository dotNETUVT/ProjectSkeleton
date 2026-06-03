using TheAdventure.Game.Entities;

namespace TheAdventure.Game.Managers;

/// <summary>Spawns and escalates falling obstacles over time.</summary>
public sealed class ObstacleManager
{
    private readonly EntityManager<Obstacle> _manager = new();
    private readonly Random _random = new();
    private float _spawnTimer;
    private float _escalationTimer;
    private float _spawnInterval = GameConfig.SpawnIntervalBase;

    public IReadOnlyList<Obstacle> Active => _manager.All;

    public void Update(float deltaSeconds, float elapsedSeconds)
    {
        _manager.Update(deltaSeconds);

        if (elapsedSeconds >= GameConfig.SpawnEscalationStartTime)
        {
            _escalationTimer += deltaSeconds;
            if (_escalationTimer >= GameConfig.SpawnRateEscalationInterval)
            {
                _escalationTimer = 0f;
                _spawnInterval = Math.Max(GameConfig.SpawnIntervalMin,
                    _spawnInterval * GameConfig.SpawnRateEscalationFactor);
            }
        }

        _spawnTimer += deltaSeconds;
        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;
            var type = (ObstacleType)_random.Next(3);
            float x  = _random.Next(0, GameConfig.ScreenWidth - GameConfig.ObstacleSize);
            _manager.Add(new Obstacle(type, x));
        }
    }

    public void Reset()
    {
        _manager.Clear();
        _spawnTimer = _escalationTimer = 0f;
        _spawnInterval = GameConfig.SpawnIntervalBase;
    }
}
