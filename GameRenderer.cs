using Silk.NET.SDL;

namespace TheAdventure;

public sealed unsafe class GameRenderer
{
    private const int CellSize = 48;
    private const int BoardOffsetX = 16;
    private const int BoardOffsetY = 16;

    private readonly Sdl sdl;

    public GameRenderer(Sdl sdl)
    {
        this.sdl = sdl;
    }

    public void Render(Renderer* renderer, Game game, int highScore)
    {
        Clear(renderer);
        DrawMap(renderer, game.Map);
        DrawCoins(renderer, game.Coins);
        DrawPlayer(renderer, game.Player);
        DrawEnemies(renderer, game.Enemies);
        DrawScoreBars(renderer, game.Score, highScore);

        if (game.State is GameState.Won or GameState.Lost)
        {
            DrawEndOverlay(renderer, game.State);
        }

        sdl.RenderPresent(renderer);
    }

    private void Clear(Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 245, 245, 245, 255);
        sdl.RenderClear(renderer);
    }

    private void DrawMap(Renderer* renderer, GameMap map)
    {
        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Width; x++)
            {
                var position = new Position(x, y);
                var tile = map.GetTile(position);

                if (tile == Tile.Wall)
                {
                    FillCell(renderer, position, 70, 70, 70, 2);
                }
                else
                {
                    FillCell(renderer, position, 220, 220, 220, 5);
                }
            }
        }
    }

    private void DrawCoins(Renderer* renderer, IReadOnlyList<Coin> coins)
    {
        foreach (var coin in coins.Where(coin => !coin.IsCollected))
        {
            FillCell(renderer, coin.Position, 230, 190, 30, 14);
        }
    }

    private void DrawPlayer(Renderer* renderer, Player player)
    {
        FillCell(renderer, player.Position, 40, 100, 220, 8);
    }

    private void DrawEnemies(Renderer* renderer, IReadOnlyList<Enemy> enemies)
    {
        foreach (var enemy in enemies)
        {
            FillCell(renderer, enemy.Position, 200, 40, 40, 8);
        }
    }

    private void DrawScoreBars(Renderer* renderer, int score, int highScore)
    {
        var scoreWidth = Math.Min(score * 4, 320);
        var highScoreWidth = Math.Min(highScore * 4, 320);

        FillRectangle(renderer, 16, 730, scoreWidth, 18, 40, 100, 220);
        FillRectangle(renderer, 16, 755, highScoreWidth, 18, 60, 160, 80);
    }

    private void DrawEndOverlay(Renderer* renderer, GameState state)
    {
        var color = state switch
        {
            GameState.Won => (R: (byte)60, G: (byte)170, B: (byte)80),
            GameState.Lost => (R: (byte)190, G: (byte)50, B: (byte)50),
            _ => (R: (byte)80, G: (byte)80, B: (byte)80)
        };

        FillRectangle(renderer, 180, 300, 440, 120, color.R, color.G, color.B);
    }

    private void FillCell(Renderer* renderer, Position position, byte r, byte g, byte b, int padding)
    {
        var x = BoardOffsetX + position.X * CellSize + padding;
        var y = BoardOffsetY + position.Y * CellSize + padding;
        var size = CellSize - padding * 2;

        FillRectangle(renderer, x, y, size, size, r, g, b);
    }

    private void FillRectangle(Renderer* renderer, int x, int y, int width, int height, byte r, byte g, byte b)
    {
        sdl.SetRenderDrawColor(renderer, r, g, b, 255);

        for (var lineY = y; lineY < y + height; lineY++)
        {
            sdl.RenderDrawLine(renderer, x, lineY, x + width, lineY);
        }
    }
}