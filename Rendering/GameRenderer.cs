using Silk.NET.Maths;
using Silk.NET.SDL;
using DungeonSnake.Game;

namespace DungeonSnake.Rendering;

public sealed unsafe class GameRenderer : IDisposable
{
    private const int SpriteSize = 16;
    private const int CellSize = 40;
    private const int DefaultBoardCells = 20;
    private const int ScoreAreaHeight = 72;
    private const int InitialWindowMargin = 16;

    private static readonly Rectangle<int> RedApple = Sprite(0, 21);
    private static readonly Rectangle<int> GreenApple = Sprite(1, 21);
    private static readonly Rectangle<int> GoldApple = Sprite(2, 21);

    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly SdlTexture _sprites;
    private readonly SdlTexture _floorLight;
    private readonly SdlTexture _floorWarm;
    private readonly SdlTexture _wall;
    private readonly TextPainter _largeText;
    private readonly TextPainter _mediumText;

    public GameRenderer(Sdl sdl, Renderer* renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
        _sprites = new SdlTexture(sdl, renderer, AssetPath.Find(Path.Combine("Assets", "Snake.png")));
        _floorLight = new SdlTexture(sdl, renderer, AssetPath.Find(Path.Combine("Assets", "Tiles", "Floors", "Floor-Sand_01 64x64.png")));
        _floorWarm = new SdlTexture(sdl, renderer, AssetPath.Find(Path.Combine("Assets", "Tiles", "Floors", "Floor-Sand_03-64x64.png")));
        _wall = new SdlTexture(sdl, renderer, AssetPath.Find(Path.Combine("Assets", "Tiles", "Walls", "Wall-Metal_04-64x64.png")));
        var font = AssetPath.Find(Path.Combine("Assets", "alagard.ttf"));
        _largeText = new TextPainter(sdl, renderer, font, 52);
        _mediumText = new TextPainter(sdl, renderer, font, 42);
    }

    public static int WindowSize => ScoreAreaHeight + CellSize * (DefaultBoardCells + 2) + InitialWindowMargin;

    public void Render(SnakeGame game)
    {
        var layout = GetLayout(game);

        _sdl.SetRenderDrawColor(_renderer, 16, 15, 22, 255);
        _sdl.RenderClear(_renderer);

        DrawBoard(game, layout);
        DrawScore(game, layout);
        DrawApple(game.Apple, layout);
        DrawSnake(game, layout);

        if (game.Status is GameStatus.Ready or GameStatus.Won or GameStatus.Lost)
        {
            DrawStatusOverlay(game, layout);
        }

        _sdl.RenderPresent(_renderer);
    }

    public void Dispose()
    {
        _mediumText.Dispose();
        _largeText.Dispose();
        _wall.Dispose();
        _floorWarm.Dispose();
        _floorLight.Dispose();
        _sprites.Dispose();
    }

    // AI-generated
    private BoardLayout GetLayout(SnakeGame game)
    {
        var rendererWidth = WindowSize;
        var rendererHeight = WindowSize;
        _sdl.GetRendererOutputSize(_renderer, ref rendererWidth, ref rendererHeight);

        // Recalculate the board position each frame so resizing keeps it centered.
        var outerWidth = (game.Width + 2) * CellSize;
        var outerHeight = (game.Height + 2) * CellSize;
        var contentTop = Math.Max(0, (rendererHeight - ScoreAreaHeight - outerHeight) / 2);
        var wallLeft = Math.Max(0, (rendererWidth - outerWidth) / 2);
        var wallTop = contentTop + ScoreAreaHeight;

        return new BoardLayout(
            BoardX: wallLeft + CellSize,
            BoardY: wallTop + CellSize,
            ScoreCenterX: wallLeft + outerWidth / 2,
            ScoreY: contentTop + 6);
    }
    // end AI-generated

    private void DrawBoard(SnakeGame game, BoardLayout layout)
    {
        // Crop the floor tile a bit to avoid the strong edge shadow on every cell.
        var floorSource = new Rectangle<int>(8, 8, 48, 48);
        var wallSource = new Rectangle<int>(0, 0, 64, 64);

        for (var y = -1; y <= game.Height; y++)
        {
            for (var x = -1; x <= game.Width; x++)
            {
                var destination = CellRect(layout, x, y);
                if (x < 0 || y < 0 || x >= game.Width || y >= game.Height)
                {
                    _sdl.RenderCopy(_renderer, _wall.Texture, ref wallSource, ref destination);
                }
                else
                {
                    var floor = (x + y) % 2 == 0 ? _floorLight : _floorWarm;
                    _sdl.RenderCopy(_renderer, floor.Texture, ref floorSource, ref destination);
                }
            }
        }
    }

    private void DrawSnake(SnakeGame game, BoardLayout layout)
    {
        var segments = game.Snake.ToArray();
        for (var index = 0; index < segments.Length; index++)
        {
            var position = segments[index];
            var source = SelectSnakeSprite(game.Score, segments, index, out var angle);
            var destination = CellRect(layout, position.X, position.Y);
            _sdl.RenderCopyEx(_renderer, _sprites.Texture, ref source, ref destination, angle, null, (RendererFlip)0);
        }
    }

    private void DrawApple(Apple apple, BoardLayout layout)
    {
        var source = apple.Type switch
        {
            AppleType.Red => RedApple,
            AppleType.Green => GreenApple,
            AppleType.Gold => GoldApple,
            _ => RedApple,
        };

        var destination = AppleRect(layout, apple.Position.X, apple.Position.Y);
        _sdl.RenderCopy(_renderer, _sprites.Texture, ref source, ref destination);
    }

    private void DrawScore(SnakeGame game, BoardLayout layout)
    {
        // The dark strip keeps the score readable over the wall tiles.
        _sdl.SetRenderDrawColor(_renderer, 12, 12, 18, 220);
        var backing = new Rectangle<int>(layout.ScoreCenterX - 232, layout.ScoreY + 5, 464, 40);
        _sdl.RenderFillRect(_renderer, ref backing);

        _largeText.DrawCentered($"SCORE {game.Score} HS {game.HighScore}", layout.ScoreCenterX, layout.ScoreY);
    }

    private void DrawStatusOverlay(SnakeGame game, BoardLayout layout)
    {
        var boardWidth = CellSize * game.Width;
        var boardHeight = CellSize * game.Height;
        var overlay = new Rectangle<int>(layout.BoardX, layout.BoardY + boardHeight / 2 - 44, boardWidth, 88);

        var (r, g, b) = game.Status switch
        {
            GameStatus.Won => ((byte)41, (byte)116, (byte)68),
            GameStatus.Lost => ((byte)104, (byte)36, (byte)40),
            _ => ((byte)34, (byte)38, (byte)52),
        };

        _sdl.SetRenderDrawColor(_renderer, r, g, b, 220);
        _sdl.RenderFillRect(_renderer, ref overlay);

        var centerX = layout.BoardX + boardWidth / 2;
        switch (game.Status)
        {
            case GameStatus.Ready:
                _mediumText.DrawCentered("PRESS SPACE", centerX, overlay.Origin.Y + 6);
                _mediumText.DrawCentered("TO PLAY", centerX, overlay.Origin.Y + 46);
                break;
            case GameStatus.Lost:
                _mediumText.DrawCentered("GAME OVER", centerX, overlay.Origin.Y + 6);
                _mediumText.DrawCentered($"SCORE {game.Score}", centerX, overlay.Origin.Y + 46);
                break;
            case GameStatus.Won:
                _mediumText.DrawCentered("YOU WON", centerX, overlay.Origin.Y + 6);
                _mediumText.DrawCentered($"SCORE {game.Score}", centerX, overlay.Origin.Y + 46);
                break;
        }
    }

    // AI-generated
    private static Rectangle<int> SelectSnakeSprite(int score, GridPosition[] segments, int index, out double angle)
    {
        angle = 0;
        var rows = SnakeRows.ForScore(score);

        // Head, middle and tail use different parts of the same sprite sheet row.
        if (segments.Length == 1)
        {
            return Sprite(1, rows.HeadRow);
        }

        if (index == 0)
        {
            angle = AngleFor(DirectionBetween(segments[1], segments[0]));
            return Sprite(1, rows.HeadRow);
        }

        if (index == segments.Length - 1)
        {
            angle = AngleFor(DirectionBetween(segments[index], segments[index - 1]));
            return Sprite(6, rows.BodyRow);
        }

        var toHead = DirectionBetween(segments[index], segments[index - 1]);
        var toTail = DirectionBetween(segments[index], segments[index + 1]);

        if (toHead.IsOppositeOf(toTail))
        {
            angle = toHead is Direction.Left or Direction.Right ? 90 : 0;
            return Sprite(0, rows.BodyRow);
        }

        angle = TurnAngle(toHead, toTail);
        return Sprite(2, rows.BodyRow);
    }

    private static Direction DirectionBetween(GridPosition from, GridPosition to)
    {
        if (to.X > from.X)
        {
            return Direction.Right;
        }

        if (to.X < from.X)
        {
            return Direction.Left;
        }

        return to.Y > from.Y ? Direction.Down : Direction.Up;
    }

    private static double AngleFor(Direction direction)
    {
        return direction switch
        {
            Direction.Up => 0,
            Direction.Right => 90,
            Direction.Down => 180,
            Direction.Left => 270,
            _ => 0,
        };
    }

    private static double TurnAngle(Direction first, Direction second)
    {
        // The turn sprite is drawn once and rotated into the needed corner.
        return (first, second) switch
        {
            (Direction.Up, Direction.Right) or (Direction.Right, Direction.Up) => 90,
            (Direction.Right, Direction.Down) or (Direction.Down, Direction.Right) => 180,
            (Direction.Down, Direction.Left) or (Direction.Left, Direction.Down) => 270,
            _ => 0,
        };
    }

    private static Rectangle<int> CellRect(BoardLayout layout, int x, int y)
    {
        return new Rectangle<int>(
            layout.BoardX + x * CellSize,
            layout.BoardY + y * CellSize,
            CellSize,
            CellSize);
    }

    private static Rectangle<int> AppleRect(BoardLayout layout, int x, int y)
    {
        var size = CellSize + 14;
        return new Rectangle<int>(
            layout.BoardX + x * CellSize + (CellSize - size) / 2,
            layout.BoardY + y * CellSize + (CellSize - size) / 2,
            size,
            size);
    }

    private static Rectangle<int> Sprite(int column, int row)
    {
        return new Rectangle<int>(column * SpriteSize, row * SpriteSize, SpriteSize, SpriteSize);
    }

    private readonly record struct SnakeRows(int BodyRow, int HeadRow)
    {
        public static SnakeRows ForScore(int score)
        {
            return score switch
            {
                >= 50 => new SnakeRows(16, 17),
                >= 25 => new SnakeRows(2, 3),
                _ => new SnakeRows(9, 10),
            };
        }
    }
    // end AI-generated

    private readonly record struct BoardLayout(int BoardX, int BoardY, int ScoreCenterX, int ScoreY);
}
