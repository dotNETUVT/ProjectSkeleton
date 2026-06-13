using System.Diagnostics;
using System.Text;
using Silk.NET.Maths;
using Silk.NET.SDL;
using StbImageSharp;

namespace TheAdventure;

public sealed unsafe class Game : IDisposable
{
    private readonly Sdl _sdl;
    private Window* _window;
    private Renderer* _renderer;

    private readonly GridManager _gridManager;
    private readonly GameManager _gameManager;

    private const int CellSize = GridManager.CellSize;
    private const int Cols = GridManager.Cols;
    private const int Rows = GridManager.Rows;
    private const int HudHeight = 40;
    private const int WindowWidth = Cols * CellSize;
    private const int WindowHeight = HudHeight + Rows * CellSize;

    private const string HighScoreFile = "highscore.txt";

    // SDL_PIXELFORMAT_ABGR8888 — matches ImageSharp Rgba32 byte order on little-endian
    private const uint PixelFormatRgba = 376840196u;

    private Texture* _texGrass;
    private Texture* _texWall;
    private Texture* _texSpawn;
    private Texture* _texGoal;
    private Texture* _texAnt;

    private int _highScore;
    private bool _highScoreSaved;

    private string _statusMessage = string.Empty;
    private TimeSpan _statusRemaining;

    public Game()
    {
        // AI GENERATED
        _sdl = new Sdl(new SdlContext());
        _sdl.Init(Sdl.InitVideo);

        _window = _sdl.CreateWindow(
            "Ant Farm"u8,
            Sdl.WindowposCentered, Sdl.WindowposCentered,
            WindowWidth, WindowHeight,
            (uint)WindowFlags.Shown);

        _renderer = _sdl.CreateRenderer(_window, -1, (uint)RendererFlags.Accelerated);

        _texGrass = LoadTexture("assets/grass.png");
        _texWall  = LoadTexture("assets/wall.png");
        _texSpawn = LoadTexture("assets/spawn.png");
        _texGoal  = LoadTexture("assets/pizza.png");
        _texAnt   = LoadTexture("assets/ant.png");
        // END AI GENERATED

        _highScore = LoadHighScore();

        _gridManager = new GridManager();
        _gameManager = new GameManager(_gridManager, _highScore);

        _gridManager.StatusMessage += msg =>
        {
            _statusMessage = msg;
            _statusRemaining = TimeSpan.FromMilliseconds(1500);
        };

        _gameManager.GameOver += () =>
        {
            SaveHighScore();
            ShowGameOverScreen();
        };
    }

    public void Run()
    {
        var stopwatch = Stopwatch.StartNew();

        while (true)
        {
            var elapsed = stopwatch.Elapsed;
            stopwatch.Restart();

            if (!ProcessEvents()) break;

            _gameManager.Advance(elapsed);

            if (_statusRemaining > TimeSpan.Zero)
            {
                _statusRemaining -= elapsed;
                if (_statusRemaining <= TimeSpan.Zero)
                    _statusMessage = string.Empty;
            }

            UpdateWindowTitle();
            Render();
        }
    }

    private bool ProcessEvents()
    {
        Event ev;
        while (_sdl.PollEvent(&ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit) return false;

            if (ev.Type == (uint)EventType.Keydown)
            {
                int scancode = (int)ev.Key.Keysym.Scancode;
                if (scancode == 41) return false; // Escape
                if (scancode == 21 && _gameManager.IsGameOver) // R
                {
                    _gameManager.Reset();
                    _statusMessage = string.Empty;
                }
            }

            if (ev.Type == (uint)EventType.Mousebuttondown && !_gameManager.IsGameOver)
            {
                if (ev.Button.Button == (byte)MouseButton.Primary)
                {
                    int mx = ev.Button.X;
                    int my = ev.Button.Y - HudHeight;
                    if (my >= 0)
                    {
                        int col = mx / CellSize;
                        int row = my / CellSize;
                        if (row >= 0 && row < Rows && col >= 0 && col < Cols)
                            _gridManager.HandleClick(new Point(row, col));
                    }
                }
            }
        }

        return true;
    }

    // AI GENERATED
    private void UpdateWindowTitle()
    {
        string title;
        if (_gameManager.IsGameOver)
        {
            title = $"GAME OVER — Score: {_gameManager.Score} | Best: {_gameManager.HighScore} — R=restart  Esc=quit";
        }
        else if (_statusMessage.Length > 0)
        {
            title = _statusMessage;
        }
        else
        {
            title = $"Ant Farm — Score: {_gameManager.Score} | Wave {_gameManager.Wave} | Lives: {_gameManager.Lives} | Best: {_gameManager.HighScore}";
        }

        var bytes = Encoding.UTF8.GetBytes(title + '\0');
        fixed (byte* p = bytes)
            _sdl.SetWindowTitle(_window, p);
    }
    // END AI GENERATED

    private void Render()
    {
        _sdl.SetRenderDrawColor(_renderer, 30, 30, 30, 255);
        _sdl.RenderClear(_renderer);

        // Grid cells
        var grid = _gridManager.Grid;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                var tex = CellTexture(grid[r, c]);
                RenderTexture(_renderer, tex, c * CellSize, HudHeight + r * CellSize, CellSize, CellSize);
            }
        }

        // Ants
        foreach (var pos in _gameManager.AntPositions)
            RenderTexture(_renderer, _texAnt, pos.C * CellSize, HudHeight + pos.R * CellSize, CellSize, CellSize);

        // HUD bar
        FillRect(_renderer, 0, 0, WindowWidth, HudHeight, 45, 45, 45);

        // Score bar (green)
        int scoreBarW = Math.Min(_gameManager.Score * 2, WindowWidth / 3);
        FillRect(_renderer, 0, 0, scoreBarW, 6, 80, 200, 80);

        // Wave squares (blue)
        for (int i = 0; i < _gameManager.Wave; i++)
            FillRect(_renderer, 5 + i * 14, 10, 10, 10, 80, 130, 220);

        // Lives rectangles (red)
        for (int i = 0; i < _gameManager.Lives; i++)
            FillRect(_renderer, 5 + i * 22, 24, 18, 12, 210, 60, 60);

        // Game over overlay
        if (_gameManager.IsGameOver)
        {
            _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
            _sdl.SetRenderDrawColor(_renderer, 0, 0, 0, 160);
            var overlay = new Rectangle<int>(new Vector2D<int>(0, 0), new Vector2D<int>(WindowWidth, WindowHeight));
            _sdl.RenderFillRect(_renderer, &overlay);
        }

        _sdl.RenderPresent(_renderer);
    }

    private Texture* CellTexture(CellType type) => type switch
    {
        CellType.Wall  => _texWall,
        CellType.Spawn => _texSpawn,
        CellType.Goal  => _texGoal,
        _                      => _texGrass,
    };

    // AI GENERATED
    private void RenderTexture(Renderer* r, Texture* tex, int x, int y, int w, int h)
    {
        var dest = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(w, h));
        _sdl.RenderCopy(r, tex, null, &dest);
    }

    private void FillRect(Renderer* r, int x, int y, int w, int h, byte cr, byte cg, byte cb)
    {
        _sdl.SetRenderDrawColor(r, cr, cg, cb, 255);
        var rect = new Rectangle<int>(new Vector2D<int>(x, y), new Vector2D<int>(w, h));
        _sdl.RenderFillRect(r, &rect);
    }

    private Texture* LoadTexture(string path)
    {
        using var stream = File.OpenRead(path);
        var image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);
        int w = image.Width, h = image.Height;

        fixed (byte* ptr = image.Data)
        {
            var surface = _sdl.CreateRGBSurfaceWithFormatFrom(ptr, w, h, 32, w * 4, PixelFormatRgba);
            var texture = _sdl.CreateTextureFromSurface(_renderer, surface);
            _sdl.FreeSurface(surface);
            return texture;
        }
    }

    private void ShowGameOverScreen()
    {
        string msg = $"Score: {_gameManager.Score}\nBest: {_gameManager.HighScore}\n\nPress R to restart or Esc to quit.";
        var title = Encoding.UTF8.GetBytes("You Lost!\0");
        var body  = Encoding.UTF8.GetBytes(msg + '\0');
        fixed (byte* t = title, b = body)
            _sdl.ShowSimpleMessageBox(0, t, b, _window);
    }
    // END AI GENERATED

    private static int LoadHighScore()
    {
        if (File.Exists(HighScoreFile) && int.TryParse(File.ReadAllText(HighScoreFile).Trim(), out int score))
            return score;
        return 0;
    }

    private void SaveHighScore()
    {
        if (_highScoreSaved) return;
        _highScoreSaved = true;
        if (_gameManager.HighScore > _highScore)
            File.WriteAllText(HighScoreFile, _gameManager.HighScore.ToString());
    }

    // AI GENERATED
    public void Dispose()
    {
        SaveHighScore();
        _gameManager.Dispose();
        if (_texGrass != null) _sdl.DestroyTexture(_texGrass);
        if (_texWall  != null) _sdl.DestroyTexture(_texWall);
        if (_texSpawn != null) _sdl.DestroyTexture(_texSpawn);
        if (_texGoal  != null) _sdl.DestroyTexture(_texGoal);
        if (_texAnt   != null) _sdl.DestroyTexture(_texAnt);
        if (_renderer != null) { _sdl.DestroyRenderer(_renderer); _renderer = null; }
        if (_window   != null) { _sdl.DestroyWindow(_window); _window = null; }
        _sdl.Quit();
    }
    // END AI GENERATED
}
