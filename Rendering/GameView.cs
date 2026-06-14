using TheAdventure.Game;

namespace TheAdventure.Rendering;

// AI-generated
public sealed class GameView
{
    private const int Cell = 32;
    private const int BoardX = 60;
    private const int BoardY = 60;
    private static readonly Rgba Background = new(20, 20, 28);
    private static readonly Rgba Frame = new(80, 80, 100);
    private static readonly Rgba Well = new(12, 12, 16);
    private static readonly Rgba Ghost = new(55, 55, 68);
    private static readonly Rgba Text = new(232, 232, 240);
    public void Draw(IRenderer renderer, TetrisGame game)
    {
        renderer.Clear(Background);
        DrawWell(renderer, game.TablaJoc);
        DrawLockedCells(renderer, game.TablaJoc);
        DrawGhost(renderer, game);
        DrawCurrent(renderer, game);
        DrawPanel(renderer, game);
        DrawOverlay(renderer, game);
        renderer.Present();
    }

    private static void DrawWell(IRenderer renderer, TablaJoc board)
    {
        renderer.FillRect(BoardX - 3, BoardY - 3, board.Coloane * Cell + 6, board.Randuri * Cell + 6, Frame);
        renderer.FillRect(BoardX, BoardY, board.Coloane * Cell, board.Randuri * Cell, Well);
    }

    private static void DrawLockedCells(IRenderer renderer, TablaJoc board)
    {
        for (int row = 0; row < board.Randuri; row++)
        {
            for (int col = 0; col < board.Coloane; col++)
            {
                int value = board.Celula(row, col);
                if (value != 0)
                {
                    DrawCell(renderer, row, col, ColorFor(( FormaPiesa)value));
                }
            }
        }
    }

    private static void DrawGhost(IRenderer renderer, TetrisGame game)
    {
        if (game.Status != GameStatus.Playing) return;

        var ghost = game.UmbraPiesa();
        if (ghost is null) return;

        foreach (var (row, col) in ghost.Blocks())
        {
            DrawCell(renderer, row, col, Ghost);
        }
    }

    private static void DrawCurrent(IRenderer renderer, TetrisGame game)
    {
        if (game.Current is null) return;

        foreach (var (row, col) in game.Current.Blocks())
        {
            DrawCell(renderer, row, col, ColorFor(game.Current.Type));
        }
    }
    private static void DrawPanel(IRenderer renderer, TetrisGame game)
    {
        int x = BoardX + game.TablaJoc.Coloane * Cell + 30;

        PixelFont.Draw(renderer, "SCORE", x, 70, 4, Text);
        PixelFont.Draw(renderer, game.Score.ToString(), x, 98, 6, Text);

        PixelFont.Draw(renderer, "HIGH", x, 150, 4, Text);
        PixelFont.Draw(renderer, game.HighScore.ToString(), x, 178, 6, Text);

        PixelFont.Draw(renderer, "LINES", x, 230, 4, Text);
        PixelFont.Draw(renderer, game.Lines.ToString(), x, 258, 6, Text);

        PixelFont.Draw(renderer, "LEVEL", x, 310, 4, Text);
        PixelFont.Draw(renderer, game.Level.ToString(), x, 338, 6, Text);

        PixelFont.Draw(renderer, "NEXT", x, 405, 4, Text);
        DrawNext(renderer, game.NextType, x, 435);
    }
    private static void DrawNext(IRenderer renderer,  FormaPiesa type, int x, int y)
    {
        const int size = 22;
        var preview = new Tetromino(type);
        for (int row = 0; row < preview.Size; row++)
        {
            for (int col = 0; col < preview.Size; col++)
            {
                if (preview.Celule[row, col])
                {
                    renderer.FillRect(x + col * size + 1, y + row * size + 1, size - 2, size - 2, ColorFor(type));
                }
            }
        }
    }

    private static void DrawOverlay(IRenderer renderer, TetrisGame game)
    {
        switch (game.Status)
        {
            case GameStatus.Paused:
                PixelFont.Draw(renderer, "PAUSED", BoardX + 28, BoardY + 280, 7, Text);
                break;
            case GameStatus.GameOver:
                PixelFont.Draw(renderer, "GAME", BoardX + 50, BoardY + 240, 9, Text);
                PixelFont.Draw(renderer, "OVER", BoardX + 50, BoardY + 300, 9, Text);
                PixelFont.Draw(renderer, "PRESS R", BoardX + 40, BoardY + 380, 4, Text);
                break;
            case GameStatus.Playing:
            default:
                break;
        }
    }
    private static void DrawCell(IRenderer renderer, int row, int col, Rgba color)
    {
        renderer.FillRect(BoardX + col * Cell + 1, BoardY + row * Cell + 1, Cell - 2, Cell - 2, color);
    }

    private static Rgba ColorFor( FormaPiesa type) => type switch
    {
         FormaPiesa.I => new Rgba(0, 240, 240),
         FormaPiesa.O => new Rgba(240, 240, 0),
         FormaPiesa.T => new Rgba(160, 0, 240),
         FormaPiesa.S => new Rgba(0, 220, 0),
         FormaPiesa.Z => new Rgba(240, 0, 0),
         FormaPiesa.J => new Rgba(40, 80, 240),
         FormaPiesa.L => new Rgba(240, 150, 0),
        _ => new Rgba(140, 140, 140),
    };
}
//end // AI-generated