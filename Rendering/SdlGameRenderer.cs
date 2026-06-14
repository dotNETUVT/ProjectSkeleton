using Silk.NET.SDL;
using TheAdventure.Game;
using TheAdventure.World;

namespace TheAdventure.Rendering;

public sealed unsafe class SdlGameRenderer
{
    private const int WindowSize = 800;

    public void Render(Sdl sdl, Renderer* renderer, GameState game)
    {
        sdl.SetRenderDrawColor(renderer, 18, 18, 24, 255);
        sdl.RenderClear(renderer);

        var cellSize = WindowSize / GameState.BoardWidth;

        DrawBoard(sdl, renderer, game, cellSize);
        DrawTreasures(sdl, renderer, game, cellSize);
        DrawExit(sdl, renderer, game, cellSize);
        DrawEnemies(sdl, renderer, game, cellSize);
        DrawPlayer(sdl, renderer, game, cellSize);

        sdl.RenderPresent(renderer);
    }

    private static void DrawBoard(Sdl sdl, Renderer* renderer, GameState game, int cellSize)
    {
        for (var y = 0; y < game.Board.Height; y++)
        {
            for (var x = 0; x < game.Board.Width; x++)
            {
                var position = new Position(x, y);
                var tile = game.Board[position];

                if (tile == Tile.Wall)
                {
                    DrawCell(sdl, renderer, position, cellSize, 80, 80, 90);
                }
                else
                {
                    DrawCell(sdl, renderer, position, cellSize, 35, 35, 45);
                }
            }
        }
    }

    private static void DrawTreasures(Sdl sdl, Renderer* renderer, GameState game, int cellSize)
    {
        foreach (var treasure in game.Treasures)
        {
            DrawCell(sdl, renderer, treasure.Position, cellSize, 230, 190, 40);
        }
    }

    private static void DrawExit(Sdl sdl, Renderer* renderer, GameState game, int cellSize)
    {
        DrawCell(sdl, renderer, game.ExitPosition, cellSize, 40, 150, 80);
    }

    private static void DrawEnemies(Sdl sdl, Renderer* renderer, GameState game, int cellSize)
    {
        foreach (var enemy in game.Enemies)
        {
            DrawCell(sdl, renderer, enemy.Position, cellSize, 180, 45, 45);
        }
    }

    private static void DrawPlayer(Sdl sdl, Renderer* renderer, GameState game, int cellSize)
    {
        DrawCell(sdl, renderer, game.Player.Position, cellSize, 70, 140, 230);
    }

    private static void DrawCell(
        Sdl sdl,
        Renderer* renderer,
        Position position,
        int cellSize,
        byte red,
        byte green,
        byte blue)
    {
        var left = position.X * cellSize;
        var top = position.Y * cellSize;
        var right = left + cellSize - 2;
        var bottom = top + cellSize - 2;


        sdl.SetRenderDrawColor(renderer, red, green, blue, 255);

        for (var y = top; y < bottom; y++)
        {
            for (var x = left; x < right; x++)
            {
                sdl.RenderDrawLine(renderer, x, y, x, y);
            }
        }
    }
}