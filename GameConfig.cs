namespace TheAdventure;

public sealed class GameConfig
{
    public int WorldWidth { get; } = 800;
    public int WorldHeight { get; } = 3200;
    public int LaneCount { get; } = 7;

    public int LaneWidth => WorldWidth / LaneCount;

    public int InitialLives { get; } = 2;

    public int PearlCount => LaneCount * 4;
    public int PearlSize => LaneWidth / 4;
    public int PearlSpawnMinY { get; } = 300;
    public int PearlSpawnMaxBottomMargin { get; } = 300;
    public int SpawnBandHeight { get; } = 180;

    public double InvulnerabilityDurationSeconds { get; } = 1.0;

    public double SharkSpawnIntervalSeconds { get; } = 1.5;
    public int SharksPerWave => Math.Max(1, LaneCount / 6);
    public int SharkWidth => LaneWidth * 4 / 5;
    public int SharkHeight => LaneWidth * 4 / 3;
    public int SharkSpeed { get; } = 320;
    public int SharkSpawnOffsetBelowCamera { get; } = 60;

    public double OctopusSpawnIntervalSeconds { get; } = 3.0;
    public int OctopusesPerWave => Math.Max(1, LaneCount / 8);
    public int OctopusHeight => LaneWidth;
    public int OctopusExtendedWidth => OctopusHeight * 3 / 2;
    public int OctopusNormalWidth => OctopusExtendedWidth / 2;
    public int OctopusSpeed { get; } = 180;
    public int OctopusSpawnOffsetBelowCamera { get; } = 80;
    public double OctopusNormalDurationSeconds { get; } = 1.5;
    public double OctopusExtendedDurationSeconds { get; } = 0.8;

    public int EnemyRemoveOffsetAboveCamera { get; } = 120;

    public int MermaidWidth => LaneWidth / 2;
    public int MermaidHeight => LaneWidth * 2 / 3;
    public int MermaidVisualSize => LaneWidth * 6 / 5;
    public int MermaidSpeed { get; } = 260;
}