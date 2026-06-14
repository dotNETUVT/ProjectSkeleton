// AI-generated
namespace TheAdventure.Game.Rendering;


public readonly record struct RgbColor(byte R, byte G, byte B, byte A = 255)
{
    public static RgbColor White => new(255, 255, 255);
    public static RgbColor Black => new(0, 0, 0);
    public static RgbColor Sky => new(112, 197, 206);
    public static RgbColor Cloud => new(240, 246, 249);
    public static RgbColor PipeBody => new(115, 191, 46);
    public static RgbColor PipeDark => new(83, 138, 33);
    public static RgbColor PipeHighlight => new(190, 232, 130);
    public static RgbColor PipeOutline => new(40, 70, 16);
    public static RgbColor GroundTop => new(222, 216, 149);
    public static RgbColor GroundBody => new(186, 167, 96);
    public static RgbColor GroundDark => new(149, 130, 70);
    public static RgbColor BirdBody => new(252, 209, 73);
    public static RgbColor BirdBelly => new(255, 244, 165);
    public static RgbColor BirdBeak => new(243, 121, 38);
    public static RgbColor BirdOutline => new(74, 49, 0);
    public static RgbColor BirdEye => new(255, 255, 255);
    public static RgbColor BirdPupil => new(20, 20, 20);
    public static RgbColor TextShadow => new(34, 34, 34, 160);
}

//end of AI-generated