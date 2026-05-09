using Microsoft.Xna.Framework;
using CatGame.Models;

namespace CatGame.Components;

/// <summary>Spawns and updates falling obstacles, escalating difficulty over time.</summary>
public class ObstacleManager
{
    private readonly List<Obstacle> _obstacles = new();
    private readonly Random _random = new();
    private float _spawnTimer;
    private float _escalationTimer;
    private float _spawnInterval;

    public IReadOnlyList<Obstacle> ActiveObstacles => _obstacles;

    public ObstacleManager() => _spawnInterval = GameConfig.SpawnIntervalBase;

    public void Update(GameTime gameTime, float elapsedSeconds)
    {
        float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;

        foreach (var obs in _obstacles)
            obs.Update(delta);
        _obstacles.RemoveAll(o => o.Position.Y > GameConfig.ScreenHeight);

        if (elapsedSeconds >= GameConfig.SpawnEscalationStartTime)
        {
            _escalationTimer += delta;
            if (_escalationTimer >= GameConfig.SpawnRateEscalationInterval)
            {
                _escalationTimer = 0f;
                _spawnInterval = Math.Max(GameConfig.SpawnIntervalMin,
                    _spawnInterval * GameConfig.SpawnRateEscalationFactor);
            }
        }

        _spawnTimer += delta;
        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0f;
            var types = Enum.GetValues<ObstacleType>();
            var type  = types[_random.Next(types.Length)];
            float x   = _random.Next(0, GameConfig.ScreenWidth - GameConfig.ObstacleSize);
            _obstacles.Add(new Obstacle(type, x, -GameConfig.ObstacleSize, GameConfig.ObstacleBaseSpeed));
        }
    }

    public void Reset()
    {
        _obstacles.Clear();
        _spawnTimer = _escalationTimer = 0f;
        _spawnInterval = GameConfig.SpawnIntervalBase;
    }
}
