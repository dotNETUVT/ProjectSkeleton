using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure.Models;

namespace TheAdventure;

/// <summary>
/// Main game class. Manages the SDL window, game loop, and orchestrates all game objects.
/// Implements IDisposable for proper SDL resource cleanup.
/// </summary>
public sealed class Game : IDisposable
{
    private const int GridWidth = 20;
    private const int GridHeight = 20;
    private const int CellSize = 40;
    private const double MoveIntervalMs = 150;

    private readonly Sdl _sdl;
    private readonly IntPtr _window;
    private readonly IntPtr _renderer;
    private readonly Snake _snake;
    private readonly Food _food;
    private readonly ScoreManager _scoreManager;

    private int _score;
    private bool _isGameOver;
    private double _moveAccumulator;
    private Direction? _pendingDirection;
    private bool _disposed;

    public Game()
    {
        _sdl = new Sdl(new SdlContext());

        var initResult = _sdl.Init(
            Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (initResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        unsafe
        {
            _window = (IntPtr)_sdl.CreateWindow(
                "Snake",
                Sdl.WindowposUndefined, Sdl.WindowposUndefined,
                GridWidth * CellSize, GridHeight * CellSize,
                (uint)WindowFlags.Shown);

            if (_window == IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    _sdl.GetErrorAsException()?.Message ?? "Failed to create window.");
            }

            _renderer = (IntPtr)_sdl.CreateRenderer(
                (Window*)_window, -1, (uint)RendererFlags.Accelerated);

            if (_renderer == IntPtr.Zero)
            {
                throw new InvalidOperationException(
                    _sdl.GetErrorAsException()?.Message ?? "Failed to create renderer.");
            }

            _sdl.RenderSetVSync((Renderer*)_renderer, 1);
        }

        _snake = new Snake(GridWidth, GridHeight);
        _food = new Food(GridWidth, GridHeight);
        _scoreManager = new ScoreManager();
    }

    /// <summary>
    /// Runs the main game loop: poll events → update → render.
    /// </summary>
    public void Run()
    {
        var timer = new Stopwatch();
        timer.Start();

        var ev = new Event();
        bool quit = false;

        while (!quit)
        {
            // --- INPUT ---
            while (_sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                {
                    quit = true;
                    break;
                }

                if (ev.Type == (uint)EventType.Keydown)
                {
                    HandleKeyDown((KeyCode)ev.Key.Keysym.Scancode);
                }
            }

            // --- UPDATE ---
            var elapsed = timer.Elapsed;
            timer.Restart();
            Update(elapsed);

            // --- RENDER ---
            Render();
        }
    }

    private void HandleKeyDown(KeyCode key)
    {
        // Restart on R when game is over
        if (_isGameOver && key is KeyCode.R)
        {
            RestartGame();
            return;
        }

        // Map key to direction using pattern matching
        Direction? direction = key switch
        {
            KeyCode.Up or KeyCode.W    => Direction.Up,
            KeyCode.Down or KeyCode.S  => Direction.Down,
            KeyCode.Left or KeyCode.A  => Direction.Left,
            KeyCode.Right or KeyCode.D => Direction.Right,
            _ => null
        };

        if (direction.HasValue)
        {
            _pendingDirection = direction;
        }
    }

    private void Update(TimeSpan elapsed)
    {
        if (_isGameOver) return;

        _moveAccumulator += elapsed.TotalMilliseconds;

        if (_moveAccumulator < MoveIntervalMs) return;

        _moveAccumulator -= MoveIntervalMs;

        // Apply pending direction change
        if (_pendingDirection.HasValue)
        {
            _snake.ChangeDirection(_pendingDirection.Value);
            _pendingDirection = null;
        }

        // Check if the snake will eat food this tick
        bool willEat = _snake.Head.Move(_snake.CurrentDirection) == _food.Position;

        bool moved = _snake.Update(grow: willEat);
        if (!moved)
        {
            _isGameOver = true;
            _scoreManager.TryUpdateHighScore(_score);
            return;
        }

        if (willEat)
        {
            _score++;
            _food.Respawn(_snake.OccupiedCells);
        }
    }

    private void Render()
    {
        unsafe
        {
            var r = (Renderer*)_renderer;

            // Background — darker when game over
            if (_isGameOver)
            {
                _sdl.SetRenderDrawColor(r, 60, 15, 15, 255);
            }
            else
            {
                _sdl.SetRenderDrawColor(r, 20, 20, 30, 255);
            }
            _sdl.RenderClear(r);

            // Grid lines
            _sdl.SetRenderDrawColor(r, 40, 40, 55, 255);
            for (int i = 0; i <= GridWidth; i++)
            {
                _sdl.RenderDrawLine(r,
                    i * CellSize, 0,
                    i * CellSize, GridHeight * CellSize);
            }
            for (int j = 0; j <= GridHeight; j++)
            {
                _sdl.RenderDrawLine(r,
                    0, j * CellSize,
                    GridWidth * CellSize, j * CellSize);
            }

            // Food — red square
            _sdl.SetRenderDrawColor(r, 220, 50, 50, 255);
            FillCell(r, _food.Position);

            // Snake — head is bright green, body is darker green
            var cells = _snake.OccupiedCells;
            for (int i = 0; i < cells.Count; i++)
            {
                if (i == 0)
                {
                    _sdl.SetRenderDrawColor(r, 100, 230, 100, 255);
                }
                else
                {
                    _sdl.SetRenderDrawColor(r, 50, 180, 50, 255);
                }
                FillCell(r, cells[i]);
            }

            // Show score in window title
            string title = _isGameOver
                ? $"GAME OVER | Score: {_score} | Best: {_scoreManager.HighScore} | R = restart"
                : $"Snake | Score: {_score} | Best: {_scoreManager.HighScore}";
            _sdl.SetWindowTitle((Window*)_window, title);

            _sdl.RenderPresent(r);
        }
    }

    /// <summary>
    /// Fills one grid cell as a rectangle with a small padding.
    /// </summary>
    private unsafe void FillCell(Renderer* renderer, GridPoint point)
    {
        int x = point.X * CellSize + 1;
        int y = point.Y * CellSize + 1;
        int size = CellSize - 2;

        for (int row = 0; row < size; row++)
        {
            _sdl.RenderDrawLine(renderer, x, y + row, x + size, y + row);
        }
    }

    private void RestartGame()
    {
        _snake.Reset();
        _food.Respawn(_snake.OccupiedCells);
        _score = 0;
        _isGameOver = false;
        _moveAccumulator = 0;
        _pendingDirection = null;
    }

    /// <summary>
    /// Disposes SDL resources. Demonstrates IDisposable.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        unsafe
        {
            _sdl.DestroyRenderer((Renderer*)_renderer);
            _sdl.DestroyWindow((Window*)_window);
        }
        _sdl.Quit();
    }
}