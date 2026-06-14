namespace TheAdventure.Game;


internal static class GameConfig
{
    public const int WindowWidth = 540;
    public const int WindowHeight = 720;

    public const int GroundHeight = 96;
    public const float GroundScrollSpeed = 180f;

    public const float Gravity = 1700f;
    public const float FlapImpulse = -520f;
    public const float MaxFallSpeed = 900f;

    public const int BirdSize = 36;
    public const int BirdStartX = 140;

    public const int PipeWidth = 72;
    public const int PipeGap = 170;
    public const int PipeSpacingPx = 240;
    public const int PipeMinTop = 60;
    public const int PipeMaxTop = WindowHeight - GroundHeight - PipeGap - 60;

    public const string HighScoreFileName = "flappy_highscore.json";
}
