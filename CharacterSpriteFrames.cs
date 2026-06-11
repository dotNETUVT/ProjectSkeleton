using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

// AI-generated
public static class CharacterSpriteFrames
{
    public const int FrameSize = 15;
    public const int DrawSize = 30;

    private const int PacmanIdleRowY = 113;
    private const int PacmanMovementRowY = 145;

    public static readonly Rectangle<int>[] PacmanIdle =
    [
        new(15, PacmanIdleRowY, FrameSize, FrameSize),
        new(30, PacmanIdleRowY, FrameSize, FrameSize),
        new(45, PacmanIdleRowY, FrameSize, FrameSize),
        new(60, PacmanIdleRowY, FrameSize, FrameSize),
    ];

    public static readonly Rectangle<int>[] PacmanMovement =
    [
        new(15, PacmanMovementRowY, FrameSize, FrameSize),
        new(30, PacmanMovementRowY, FrameSize, FrameSize),
        new(45, PacmanMovementRowY, FrameSize, FrameSize),
    ];

    // Red teardrop: avoid labeled-row cells that contain split two-blob frames.
    public static readonly Rectangle<int>[] EnemyIdle =
    [
        new(95, 113, FrameSize, FrameSize),
        new(112, 113, FrameSize, FrameSize),
    ];

    public static readonly Rectangle<int>[] EnemyMovement =
    [
        new(95, 145, FrameSize, FrameSize),
        new(110, 145, FrameSize, FrameSize),
        new(125, 145, FrameSize, FrameSize),
    ];
}
// end AI-generated
