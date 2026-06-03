namespace TheAdventure.Game;

public static class GameConfig
{
    public const int   ScreenWidth              = 800;
    public const int   ScreenHeight             = 600;
    public const int   TargetFps                = 60;

    public const int   PlayerWidth              = 64;
    public const int   PlayerHeight             = 64;
    public const float PlayerStepSize           = 4f;

    public const int   ObstacleSize                = 40;
    public const float ObstacleBaseSpeed           = 150f;
    public const float SpawnIntervalBase           = 1.5f;
    public const float SpawnIntervalMin            = 0.5f;
    public const float SpawnEscalationStartTime    = 30f;
    public const float SpawnRateEscalationInterval = 15f;
    public const float SpawnRateEscalationFactor   = 0.80f;

    public const int   BatWidth         = 48;
    public const int   BatHeight        = 48;
    public const int   BatFrameCount    = 4;
    public const int   BatFrameSize     = 32;
    public const float BatAnimFps       = 8f;
    public const float BatDescentSpeed  = 30f;
    public const int   BatMaxHp         = 3;
    public const float BatSpawnInterval = 6f;
    public const int   HpBarWidth       = 40;
    public const int   HpBarHeight      = 6;
    public const int   HpBarOffsetY     = 6;

    public const int   ProjectileSize     = 12;
    public const float ProjectileSpeed    = 350f;
    public const float ProjectileCooldown = 0.4f;

    public const float ScorePerSecond   = 1f;
    public const int   ScoreBatKill     = 10;
    public const int   ScoreSwiftBatKill = 5;
    public const float WinTimeSecs      = 120f;

    public const int   SwiftBatWidth         = 28;
    public const int   SwiftBatHeight        = 28;
    public const float SwiftBatDescentSpeed  = 80f;
    public const float SwiftBatSpawnInterval = 10f;

    public static string HighScoreFile =>
        Path.Combine(
            Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!,
            "highscore.json");
}
