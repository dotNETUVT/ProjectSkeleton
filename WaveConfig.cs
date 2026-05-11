using System.Collections.Generic;

namespace TheAdventure;

public class WaveConfig
{
    public int waveNumber { get; set; }
    public float spawnDelay { get; set; }
    public List<ZombieTypeConfig> zombieTypes { get; set; } = null!;
    public string completionMessage { get; set; } = null!;
}

public class ZombieTypeConfig
{
    public string type { get; set; } = null!;
    public int count { get; set; }
}