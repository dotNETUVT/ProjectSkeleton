using System;
using System.Linq;
using System.Threading.Tasks;

namespace TheAdventure;

public static class Program
{
    public static async Task Main()
    {
        Console.Title = "Treasure Maze";
        Console.CursorVisible = false;

        var game = new Game();
        var scoreStore = new ScoreStore("highscore.txt");
        var highScore = await scoreStore.LoadHighScoreAsync();

        var quit = false;

        while (!quit)
        {
            Render(game, highScore);

            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Escape)
            {
                quit = true;
                continue;
            }

            if (key.Key == ConsoleKey.R)
            {
                game.Reset();
                continue;
            }

            if (game.State != GameState.Playing)
            {
                continue;
            }

            var direction = ReadDirection(key.Key);

            if (direction != Direction.None)
            {
                game.MovePlayer(direction);
                game.Update(TimeSpan.FromMilliseconds(900));
            }

            if (game.Score > highScore)
            {
                highScore = game.Score;
                await scoreStore.SaveHighScoreAsync(highScore);
            }
        }

        Console.ResetColor();
        Console.CursorVisible = true;
        Console.Clear();
    }

    private static Direction ReadDirection(ConsoleKey key)
    {
        return key switch
        {
            ConsoleKey.W or ConsoleKey.UpArrow => Direction.Up,
            ConsoleKey.S or ConsoleKey.DownArrow => Direction.Down,
            ConsoleKey.A or ConsoleKey.LeftArrow => Direction.Left,
            ConsoleKey.D or ConsoleKey.RightArrow => Direction.Right,
            _ => Direction.None
        };
    }

    private static void Render(Game game, int highScore)
    {
        Console.Clear();
        Console.ResetColor();

        Console.WriteLine("Treasure Maze");
        Console.WriteLine("Move: WASD or arrows | Restart: R | Quit: Esc");
        Console.WriteLine();

        for (var y = 0; y < game.Map.Height; y++)
        {
            for (var x = 0; x < game.Map.Width; x++)
            {
                var position = new Position(x, y);
                DrawCell(game, position);
            }

            Console.WriteLine();
        }

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine($"Score: {game.Score} | High score: {highScore} | Coins left: {game.RemainingCoins}");

        switch (game.State)
        {
            case GameState.Won:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("You won! Press R to play again or Esc to quit.");
                break;

            case GameState.Lost:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You lost! Press R to play again or Esc to quit.");
                break;

            case GameState.Playing:
                Console.ResetColor();
                Console.WriteLine("Collect all coins and avoid enemies.");
                break;
        }

        Console.ResetColor();
    }

    private static void DrawCell(Game game, Position position)
    {
        if (game.Player.Position == position)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write('P');
            return;
        }

        if (game.Enemies.Any(enemy => enemy.Position == position))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write('E');
            return;
        }

        if (game.Coins.Any(coin => !coin.IsCollected && coin.Position == position))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write('o');
            return;
        }

        if (game.Map.GetTile(position) == Tile.Wall)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write('#');
            return;
        }

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write('.');
    }
}