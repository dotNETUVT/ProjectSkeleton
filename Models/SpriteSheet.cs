using System.Text.Json;
using Silk.NET.SDL;

namespace TheAdventure.Models;
// AI-generated
public sealed class SpriteSheet
{
    public struct Position
    {
        public int Row { get; set; }
        public int Col { get; set; }
    }

    public struct Offset
    {
        public int OffsetX { get; set; }
        public int OffsetY { get; set; }
    }

    public sealed class Animation
    {
        public Position StartFrame { get; set; }
        public Position EndFrame { get; set; }
        public RendererFlip Flip { get; set; } = RendererFlip.None;
        public int DurationMs { get; set; }
        public bool Loop { get; set; }
    }

    private int _textureId;
    private DateTimeOffset _animationStart = DateTimeOffset.MinValue;

    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    public int FrameWidth { get; set; }
    public int FrameHeight { get; set; }
    public Offset FrameCenter { get; set; }
    public string? FileName { get; set; }
    public Animation? ActiveAnimation { get; private set; }
    public string? ActiveAnimationName { get; private set; }
    public Dictionary<string, Animation> Animations { get; set; } = new();

    public static SpriteSheet Load(GameRenderer renderer, string fileName, string directory)
    {
        var json = File.ReadAllText(Path.Combine(directory, fileName));
        var spriteSheet = JsonSerializer.Deserialize<SpriteSheet>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (spriteSheet == null)
        {
            throw new InvalidOperationException($"Failed to load sprite sheet: {fileName}");
        }

        if (string.IsNullOrWhiteSpace(spriteSheet.FileName))
        {
            throw new InvalidOperationException($"Sprite sheet {fileName} does not have a file name.");
        }

        if (spriteSheet.FrameWidth <= 0 || spriteSheet.FrameHeight <= 0)
        {
            throw new InvalidOperationException($"Sprite sheet {fileName} has invalid frame dimensions.");
        }

        if (spriteSheet.RowCount <= 0 || spriteSheet.ColumnCount <= 0)
        {
            throw new InvalidOperationException($"Sprite sheet {fileName} has invalid row or column count.");
        }

        spriteSheet._textureId = renderer.LoadTexture(Path.Combine(directory, spriteSheet.FileName));

        return spriteSheet;
    }

    public void ActivateAnimation(string name)
    {
        if (ActiveAnimationName == name && ActiveAnimation != null)
        {
            return;
        }

        if (!Animations.TryGetValue(name, out var animation))
        {
            return;
        }

        ActiveAnimation = animation;
        ActiveAnimationName = name;
        _animationStart = DateTimeOffset.Now;
    }

    public bool IsActiveAnimationFinished()
    {
        if (ActiveAnimation == null)
        {
            return true;
        }

        if (ActiveAnimation.Loop)
        {
            return false;
        }

        var millisecondsSinceStart = (DateTimeOffset.Now - _animationStart).TotalMilliseconds;
        return millisecondsSinceStart >= ActiveAnimation.DurationMs;
    }
    public void Render(GameRenderer renderer, (int X, int Y) center, int width, int height)
    {
        if (ActiveAnimation == null)
        {
            renderer.RenderTexture(
                _textureId,
                0,
                0,
                FrameWidth,
                FrameHeight,
                center.X - width / 2,
                center.Y - height / 2,
                width,
                height
            );

            return;
        }

        var totalFrames = (ActiveAnimation.EndFrame.Row - ActiveAnimation.StartFrame.Row) * ColumnCount +
                          ActiveAnimation.EndFrame.Col - ActiveAnimation.StartFrame.Col + 1;

        var millisecondsSinceStart = (DateTimeOffset.Now - _animationStart).TotalMilliseconds;
        var millisecondsPerFrame = ActiveAnimation.DurationMs / (double)totalFrames;
        var currentFrame = (int)(millisecondsSinceStart / millisecondsPerFrame);

        if (currentFrame >= totalFrames)
        {
            if (ActiveAnimation.Loop)
            {
                _animationStart = DateTimeOffset.Now;
                currentFrame = 0;
            }
            else
            {
                currentFrame = totalFrames - 1;
            }
        }

        var absoluteFrame = ActiveAnimation.StartFrame.Row * ColumnCount + ActiveAnimation.StartFrame.Col + currentFrame;
        var currentRow = absoluteFrame / ColumnCount;
        var currentCol = absoluteFrame % ColumnCount;

        renderer.RenderTexture(
            _textureId,
            currentCol * FrameWidth,
            currentRow * FrameHeight,
            FrameWidth,
            FrameHeight,
            center.X - width / 2,
            center.Y - height / 2,
            width,
            height,
            ActiveAnimation.Flip
        );
    }

    public void RenderFrameOnScreen(
        GameRenderer renderer,
        int row,
        int col,
        int x,
        int y,
        int width,
        int height)
    {
        renderer.RenderTextureOnScreen(
            _textureId,
            col * FrameWidth,
            row * FrameHeight,
            FrameWidth,
            FrameHeight,
            x,
            y,
            width,
            height
        );
    }

        public SpriteSheet CreateInstance()
    {
        return new SpriteSheet
        {
            _textureId = _textureId,
            RowCount = RowCount,
            ColumnCount = ColumnCount,
            FrameWidth = FrameWidth,
            FrameHeight = FrameHeight,
            FrameCenter = FrameCenter,
            FileName = FileName,
            Animations = Animations
        };
    }
}
// end AI-generated