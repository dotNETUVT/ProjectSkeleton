using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Game
{
    private readonly string _mazePath;
    private Maze _maze;
    private readonly Pacman _pacman;
    private readonly List<Enemy> _enemies;
    private readonly Random _random = new();

    private GameState _state = GameState.Playing;

    public int WindowWidth => _maze.Width * Maze.TileSize;
    public int WindowHeight => _maze.Height * Maze.TileSize;

    public Game(string mazePath)
    {
        _mazePath = mazePath;
        _maze = Maze.LoadFromFile(mazePath);
        _pacman = CreatePacman(_maze);
        _enemies = CreateEnemies(_maze);
    }

    public void OnKeyDown(KeyCode key)
    {
        if (key == KeyCode.R && _state is GameState.Won or GameState.Lost)
        {
            Restart();
        }
    }

    public void Update(TimeSpan elapsed, ReadOnlySpan<byte> keyboardState)
    {
        if (_state != GameState.Playing)
        {
            return;
        }

        var context = new GameUpdateContext
        {
            Maze = _maze,
            KeyboardState = keyboardState,
            Elapsed = elapsed,
            Random = _random,
            State = _state,
        };

        _pacman.Update(context);

        foreach (var enemy in _enemies)
        {
            enemy.Update(context);
        }

        if (_enemies.Any(enemy => CirclesOverlap(_pacman, enemy)))
        {
            _state = GameState.Lost;
            Console.WriteLine("Game over! Press R to restart.");
            return;
        }

        if (_maze.RemainingCoins == 0)
        {
            _state = GameState.Won;
            Console.WriteLine("You win! Press R to restart.");
        }
    }

    public unsafe void Draw(Sdl sdl, Renderer* renderer)
    {
        switch (_state)
        {
            case GameState.Playing:
                sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
                break;
            case GameState.Won:
                sdl.SetRenderDrawColor(renderer, 0, 40, 0, 255);
                break;
            case GameState.Lost:
                sdl.SetRenderDrawColor(renderer, 40, 0, 0, 255);
                break;
        }

        sdl.RenderClear(renderer);

        _maze.Draw(sdl, renderer);
        _pacman.Draw(sdl, renderer);

        foreach (var enemy in _enemies)
        {
            enemy.Draw(sdl, renderer);
        }

        const int scorePadding = 8;
        BitmapFont.DrawScore(
            sdl,
            renderer,
            _maze.EatenCoins,
            WindowWidth - scorePadding,
            scorePadding);
    }

    private void Restart()
    {
        _maze = Maze.LoadFromFile(_mazePath);

        var (pacmanX, pacmanY) = _maze.TileCenter(_maze.PacmanStart.X, _maze.PacmanStart.Y);
        _pacman.ResetPosition(pacmanX, pacmanY);

        _enemies.Clear();
        _enemies.AddRange(CreateEnemies(_maze));
        _state = GameState.Playing;
    }

    private static Pacman CreatePacman(Maze maze)
    {
        var (centerX, centerY) = maze.TileCenter(maze.PacmanStart.X, maze.PacmanStart.Y);
        return new Pacman(centerX, centerY);
    }

    private static List<Enemy> CreateEnemies(Maze maze)
    {
        var enemies = maze.EnemySpawns
            .Select(spawn =>
            {
                var (centerX, centerY) = maze.TileCenter(spawn.X, spawn.Y);
                return new Enemy(centerX, centerY);
            })
            .ToList();

        if (enemies.Count == 0)
        {
            var fallback = maze.TileCenter(maze.PacmanStart.X + 2, maze.PacmanStart.Y);
            enemies.Add(new Enemy(fallback.X, fallback.Y));
        }

        return enemies;
    }

    private static bool CirclesOverlap(CircleCharacter first, CircleCharacter second)
    {
        var deltaX = first.X - second.X;
        var deltaY = first.Y - second.Y;
        var combinedRadius = first.Radius + second.Radius;

        return deltaX * deltaX + deltaY * deltaY <= combinedRadius * combinedRadius;
    }
}
