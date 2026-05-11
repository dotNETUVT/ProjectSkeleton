using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace TheAdventure;

public class WaveManager
{
    private List<WaveConfig> _waves = null!;
    private int _currentWaveIndex = -1;
    private WaveConfig _currentWave = null!;
    private List<string> _enemiesToSpawn = null!;
    private int _spawnIndex = 0;
    private float _spawnCooldown = 0f;
    private bool _waveInProgress = false;
    private bool _waveCompleted = false;
    public int CompletedWaves { get; private set; } = 0;
    public event Action<string> OnWaveComplete = null!;
    public int CurrentWaveNumber => _currentWave?.waveNumber ?? 0;
    public float CurrentHealthMultiplier { get; private set; } = 1.0f;
    public int TotalEnemiesInCurrentWave => _enemiesToSpawn?.Count ?? 0;
    private Random _rand = new Random();
    
    public WaveManager()
    {
        LoadWaves();
    }
    
    private void LoadWaves()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WaveData.json");
        if (!File.Exists(path))
        {
            CreateDefaultWaves(path);
        }
        
        string json = File.ReadAllText(path);
        var wrapper = JsonSerializer.Deserialize<WaveWrapper>(json);
        if (wrapper?.Waves == null || wrapper.Waves.Count == 0)
        {
            CreateDefaultWaves(path);
            json = File.ReadAllText(path);
            wrapper = JsonSerializer.Deserialize<WaveWrapper>(json);
        }
        _waves = wrapper?.Waves ?? new List<WaveConfig>();
    }
    
    private void CreateDefaultWaves(string path)
    {
        var defaultWaves = new WaveWrapper
        {
            Waves = new List<WaveConfig>
            {
                new WaveConfig { waveNumber = 1, spawnDelay = 1.0f, zombieTypes = new List<ZombieTypeConfig> { new ZombieTypeConfig { type = "zombie", count = 5 } }, completionMessage = "Wave 1 cleared! 5 zombies defeated." },
                new WaveConfig { waveNumber = 2, spawnDelay = 0.8f, zombieTypes = new List<ZombieTypeConfig> { new ZombieTypeConfig { type = "zombie", count = 10 } }, completionMessage = "Wave 2 cleared! 10 zombies down." },
                new WaveConfig { waveNumber = 3, spawnDelay = 0.6f, zombieTypes = new List<ZombieTypeConfig> { new ZombieTypeConfig { type = "zombie", count = 15 } }, completionMessage = "Wave 3 cleared! Getting harder." },
                new WaveConfig { waveNumber = 4, spawnDelay = 0.7f, zombieTypes = new List<ZombieTypeConfig> { new ZombieTypeConfig { type = "zombie", count = 10 }, new ZombieTypeConfig { type = "skeleton", count = 8 } }, completionMessage = "Wave 4 cleared! Skeletons appear." },
                new WaveConfig { waveNumber = 5, spawnDelay = 0.4f, zombieTypes = new List<ZombieTypeConfig> { new ZombieTypeConfig { type = "zombie", count = 15 }, new ZombieTypeConfig { type = "skeleton", count = 15 } }, completionMessage = "Wave 5 cleared! Mixed horde." }
            }
        };
        string json = JsonSerializer.Serialize(defaultWaves, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }
    
    public void StartFirstWave()
    {
        if (_waves == null || _waves.Count == 0) return;
        _currentWaveIndex = 0;
        StartCurrentWave();
    }
    
    private void StartCurrentWave()
    {
        if (_currentWaveIndex >= _waves.Count)
            GenerateDynamicWave(_currentWaveIndex + 1);
        else
            _currentWave = _waves[_currentWaveIndex];
        
        CurrentHealthMultiplier = (float)Math.Pow(1.1, CurrentWaveNumber - 1);
        
        _enemiesToSpawn = new List<string>();
        foreach (var type in _currentWave.zombieTypes)
            for (int i = 0; i < type.count; i++)
                _enemiesToSpawn.Add(type.type);
        
        _enemiesToSpawn = _enemiesToSpawn.OrderBy(x => _rand.Next()).ToList();
        _spawnIndex = 0;
        _spawnCooldown = 0f;
        _waveInProgress = true;
        _waveCompleted = false;
    }
    
    private void GenerateDynamicWave(int waveNumber)
    {
        _currentWave = new WaveConfig
        {
            waveNumber = waveNumber,
            spawnDelay = Math.Max(0.2f, 1.0f - (waveNumber - 1) * 0.02f),
            zombieTypes = new List<ZombieTypeConfig>(),
            completionMessage = $"Wave {waveNumber} cleared! Endless mode."
        };
        
        int totalEnemies = Math.Min(200, 20 + (waveNumber - 1) * 2);
        var types = new List<string> { "zombie", "skeleton", "mage", "bringerOfDeath", "necromancer" };
        float factor = Math.Min(0.5f, (waveNumber - 1) * 0.03f);
        float[] weights = types.Select((t, i) => (float)Math.Exp(factor * i)).ToArray();
        float sum = weights.Sum();
        for (int i = 0; i < weights.Length; i++) weights[i] /= sum;
        
        int remaining = totalEnemies;
        for (int i = 0; i < types.Count - 1; i++)
        {
            int count = (int)(weights[i] * totalEnemies);
            if (count > remaining) count = remaining;
            if (count > 0)
                _currentWave.zombieTypes.Add(new ZombieTypeConfig { type = types[i], count = count });
            remaining -= count;
        }
        if (remaining > 0)
            _currentWave.zombieTypes.Add(new ZombieTypeConfig { type = types.Last(), count = remaining });
        
        if (waveNumber > 20) _currentWave.zombieTypes.RemoveAll(t => t.type == "zombie");
        if (waveNumber > 30) _currentWave.zombieTypes.RemoveAll(t => t.type == "skeleton");
    }
    
    public void Update(float dt, List<Enemy> currentEnemies, Action<string> spawnEnemyCallback)
    {
        if (!_waveInProgress) return;
        
        if (_spawnIndex >= _enemiesToSpawn.Count && currentEnemies.Count == 0)
        {
            CompletedWaves++;
            _waveInProgress = false;
            _waveCompleted = true;
            OnWaveComplete?.Invoke(_currentWave.completionMessage);
            return;
        }
        
        if (_spawnIndex < _enemiesToSpawn.Count)
        {
            _spawnCooldown -= dt;
            if (_spawnCooldown <= 0)
            {
                spawnEnemyCallback(_enemiesToSpawn[_spawnIndex]);
                _spawnIndex++;
                _spawnCooldown = _currentWave.spawnDelay;
            }
        }
    }
    
    public bool IsWaveCompleted() => _waveCompleted;
    
    public void NextWave()
    {
        if (_waveCompleted)
        {
            _currentWaveIndex++;
            StartCurrentWave();
        }
    }
    
    private class WaveWrapper
    {
        public List<WaveConfig> Waves { get; set; } = null!;
    }
    
}