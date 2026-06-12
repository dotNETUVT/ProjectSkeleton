
namespace TheAdventure;

public readonly record struct Rgba(byte R, byte G, byte B, byte A)
{
    public static Rgba Black { get; } = new(16, 18, 24, 255);
    public static Rgba White { get; } = new(238, 242, 247, 255);
    public static Rgba Floor { get; } = new(48, 58, 66, 255);
    public static Rgba Wall { get; } = new(28, 33, 39, 255);
    public static Rgba Trap { get; } = new(114, 35, 50, 255);
    public static Rgba Player { get; } = new(56, 189, 248, 255);
    public static Rgba Enemy { get; } = new(239, 68, 68, 255);
    public static Rgba Coin { get; } = new(250, 204, 21, 255);
    public static Rgba Key { get; } = new(251, 146, 60, 255);
    public static Rgba ExitLocked { get; } = new(99, 102, 241, 255);
    public static Rgba ExitOpen { get; } = new(34, 197, 94, 255);
    public static Rgba Hud { get; } = new(148, 163, 184, 255);
}

