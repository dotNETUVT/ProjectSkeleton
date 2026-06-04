using Silk.NET.Maths;
using Silk.NET.SDL;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Worm;

public sealed class SdlInitializationException : Exception
{
    public SdlInitializationException(string message) : base(message) { }
}

public enum GameState { StartMenu, Playing, GameOver }

public sealed class Worm
{
    public List<(int X, int Y)> Body { get; }
    public (int X, int Y) Direction { get; private set; }
    public (int X, int Y) NextDirection { get; set; }

    public Worm(int startX, int startY)
    {
        Body = [(startX, startY), (startX, startY + 1), (startX, startY + 2)];
        Direction = (0, -1);
        NextDirection = (0, -1);
    }

    public void CommitDirection() => Direction = NextDirection;

    public (int X, int Y) NextHeadPosition(int gridSize)
    {
        var (hx, hy) = Body[0];
        int nx = (hx + Direction.X + gridSize) % gridSize;
        int ny = (hy + Direction.Y + gridSize) % gridSize;
        return (nx, ny);
    }

    public bool Overlaps((int X, int Y) pos) =>
        Body.Any(seg => seg == pos);

    public void Move((int X, int Y) newHead)
    {
        Body.Insert(0, newHead);
        Body.RemoveAt(Body.Count - 1);
    }

    public void Grow((int X, int Y) newHead) =>
        Body.Insert(0, newHead);
}

public unsafe sealed class Game : IDisposable
{
    // Constants
    private const int WindowSize = 800;
    private const int GridSize = 20;
    private const int CellSize = WindowSize / GridSize;
    private const int TickMs = 120;
    private const string SaveFile = "highscore.txt";

    // Pixel font
    // AI-generated (except for "N" and "K")
    private static readonly IReadOnlyDictionary<char, string[]> Font =
        new Dictionary<char, string[]>
        {
            ['0'] = ["XXX", "X X", "X X", "X X", "X X", "X X", "XXX"],
            ['1'] = [" X ", "XX ", " X ", " X ", " X ", " X ", "XXX"],
            ['2'] = ["XXX", "  X", "  X", "XXX", "X  ", "X  ", "XXX"],
            ['3'] = ["XXX", "  X", "  X", "XXX", "  X", "  X", "XXX"],
            ['4'] = ["X X", "X X", "X X", "XXX", "  X", "  X", "  X"],
            ['5'] = ["XXX", "X  ", "X  ", "XXX", "  X", "  X", "XXX"],
            ['6'] = ["XXX", "X  ", "X  ", "XXX", "X X", "X X", "XXX"],
            ['7'] = ["XXX", "  X", "  X", "  X", "  X", "  X", "  X"],
            ['8'] = ["XXX", "X X", "X X", "XXX", "X X", "X X", "XXX"],
            ['9'] = ["XXX", "X X", "X X", "XXX", "  X", "  X", "XXX"],
            ['A'] = [" X ", "X X", "X X", "XXX", "X X", "X X", "X X"],
            ['B'] = ["XX ", "X X", "X X", "XX ", "X X", "X X", "XX "],
            ['C'] = ["XXX", "X  ", "X  ", "X  ", "X  ", "X  ", "XXX"],
            ['E'] = ["XXX", "X  ", "X  ", "XXX", "X  ", "X  ", "XXX"],
            ['G'] = ["XXX", "X  ", "X  ", "X X", "X X", "X X", "XXX"],
            ['H'] = ["X X", "X X", "X X", "XXX", "X X", "X X", "X X"],
            ['I'] = ["XXX", " X ", " X ", " X ", " X ", " X ", "XXX"],
            ['K'] = ["X X", "X X", "X X", "X X", "XX ", "X X", "X X"],
            ['L'] = ["X  ", "X  ", "X  ", "X  ", "X  ", "X  ", "XXX"],
            ['M'] = ["X X", "XXX", "XXX", "X X", "X X", "X X", "X X"],
            ['N'] = ["XX ", "X X", "X X", "X X", "X X", "X X", "X X"],
            ['O'] = ["XXX", "X X", "X X", "X X", "X X", "X X", "XXX"],
            ['P'] = ["XX ", "X X", "X X", "XX ", "X  ", "X  ", "X  "],
            ['R'] = ["XXX", "X X", "X X", "XXX", "XX ", "X X", "X X"],
            ['S'] = ["XXX", "X  ", "X  ", "XXX", "  X", "  X", "XXX"],
            ['T'] = ["XXX", " X ", " X ", " X ", " X ", " X ", " X "],
            ['V'] = ["X X", "X X", "X X", "X X", "X X", " X ", " X "],
            ['W'] = ["X X", "X X", "X X", "X X", "XXX", "XXX", "X X"],
            ['Y'] = ["X X", "X X", "X X", " X ", " X ", " X ", " X "],
            [':'] = [" ", "X", " ", " ", " ", "X", " "],
            [' '] = ["   ", "   ", "   ", "   ", "   ", "   ", "   "],
        };
    //end AI-generated

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
    private static extern Surface* SDL_LoadBMP_RW(void* src, int freesrc);

    [DllImport("SDL2", CallingConvention = CallingConvention.Cdecl)]
    private static extern void* SDL_RWFromFile(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string file,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string mode);

    // SDL handles
    private readonly Sdl _sdl;
    private readonly IntPtr _window;
    private readonly IntPtr _renderer;
    private readonly IntPtr _bgTexture;

    // Game state
    private bool _quit;
    private GameState _state = GameState.StartMenu;
    private int _score;
    private int _highScore;
    private Worm _worm;
    private (int X, int Y) _food;

    private readonly Random _rng = new();
    private readonly Stopwatch _tick = new();

    public Game()
    {
        _sdl = new Sdl(new SdlContext());

        if (_sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer) < 0)
            throw new SdlInitializationException("Failed to initialize SDL");

        _window = (IntPtr)_sdl.CreateWindow(
            "Worm Game",
            Sdl.WindowposUndefined, Sdl.WindowposUndefined,
            WindowSize, WindowSize,
            (uint)WindowFlags.AllowHighdpi);

        if (_window == IntPtr.Zero)
            throw new SdlInitializationException("Failed to create window");

        _renderer = (IntPtr)_sdl.CreateRenderer(
            (Window*)_window, -1, (uint)RendererFlags.Accelerated);

        if (_renderer == IntPtr.Zero)
            throw new SdlInitializationException("Failed to create renderer");

        _sdl.RenderSetVSync((Renderer*)_renderer, 1);

        var rw = SDL_RWFromFile("dirt.bmp", "rb");
        if (rw == null)
            throw new SdlInitializationException("Failed to open dirt.bmp");

        var surface = SDL_LoadBMP_RW(rw, 1);
        if (surface == null)
            throw new SdlInitializationException("Failed to load background");

        _bgTexture = (IntPtr)_sdl.CreateTextureFromSurface((Renderer*)_renderer, surface);
        _sdl.FreeSurface(surface);

        if (_bgTexture == IntPtr.Zero)
            throw new SdlInitializationException("Failed to create background texture");

        _highScore = LoadHighScore();

        _worm = new Worm(GridSize / 2, GridSize / 2);
        _food = SpawnFood();
    }

    public void Run()
    {
        var ev = new Event();
        _tick.Start();

        while (!_quit)
        {
            HandleEvents(ref ev);
            Update();
            Render();
        }
    }

    public void Dispose()
    {
        _sdl.DestroyTexture((Texture*)_bgTexture);
        _sdl.DestroyRenderer((Renderer*)_renderer);
        _sdl.DestroyWindow((Window*)_window);
        _sdl.Quit();
        _sdl.Dispose();
        GC.SuppressFinalize(this);
    }

    private void StartNewGame()
    {
        _score = 0;
        _worm = new Worm(GridSize / 2, GridSize / 2);
        _food = SpawnFood();
        _tick.Restart();
        _state = GameState.Playing;
    }

    private (int X, int Y) SpawnFood()
    {
        var free = Enumerable
            .Range(0, GridSize * GridSize)
            .Select(i => (X: i % GridSize, Y: i / GridSize))
            .Where(p => !_worm.Overlaps(p))
            .ToList();

        return free.Count > 0 ? free[_rng.Next(free.Count)] : (0, 0);
    }

    // Inputs
    private void HandleEvents(ref Event ev)
    {
        while (_sdl.PollEvent(ref ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit) { _quit = true; return; }
            if (ev.Type != (uint)EventType.Keydown) continue;

            var key = (KeyCode)ev.Key.Keysym.Scancode;

            if (key == KeyCode.Escape) { _quit = true; return; }

            switch (_state)
            {
                case GameState.StartMenu:
                case GameState.GameOver:
                    StartNewGame();
                    return;

                case GameState.Playing:
                    _worm.NextDirection = key switch
                    {
                        KeyCode.Up or KeyCode.W when _worm.Direction.Y != 1 => (0, -1),
                        KeyCode.Down or KeyCode.S when _worm.Direction.Y != -1 => (0, 1),
                        KeyCode.Left or KeyCode.A when _worm.Direction.X != 1 => (-1, 0),
                        KeyCode.Right or KeyCode.D when _worm.Direction.X != -1 => (1, 0),
                        _ => _worm.NextDirection,
                    };
                    break;
            }
        }
    }

    private void Update()
    {
        if (_state != GameState.Playing || _tick.ElapsedMilliseconds <= TickMs) return;

        _worm.CommitDirection();
        var newHead = _worm.NextHeadPosition(GridSize);

        if (_worm.Overlaps(newHead))
        {
            _state = GameState.GameOver;
            _highScore = Math.Max(_score, _highScore);
            SaveHighScore(_highScore);
        }

        else if (newHead == _food)
        {
            _score += 10;
            _worm.Grow(newHead);
            _food = SpawnFood();
        }

        else
        {
            _worm.Move(newHead);
        }

        _tick.Restart();
    }

    private void Render()
    {
        var r = (Renderer*)_renderer;

        _sdl.SetRenderDrawColor(r, 30, 30, 30, 255);
        _sdl.RenderClear(r);
        _sdl.RenderCopy(r, (Texture*)_bgTexture, null, null);

        switch (_state)
        {
            case GameState.StartMenu:
                RenderStartMenu(r);
                break;

            case GameState.Playing:

            case GameState.GameOver:
                RenderHud(r);
                RenderFood(r);
                RenderWorm(r);
                if (_state == GameState.GameOver) RenderGameOver(r);
                break;
        }

        _sdl.RenderPresent(r);
    }

    private void RenderHud(Renderer* r)
    {
        _sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
        DrawText(r, $"SCORE:{_score}", 8, 8, 3);

        string hi = $"HIGHSCORE:{_highScore}";
        DrawText(r, hi, WindowSize - MeasureText(hi, 3) - 8, 8, 3);
    }

    private void RenderFood(Renderer* r)
    {
        _sdl.SetRenderDrawColor(r, 200, 50, 50, 255);
        FillCell(r, _food.X, _food.Y);
    }

    private void RenderWorm(Renderer* r)
    {
        for (int i = 0; i < _worm.Body.Count; i++)
        {
            var (bx, by) = _worm.Body[i];
            if (i == 0)
                _sdl.SetRenderDrawColor(r, 20, 120, 20, 255);  // the head is darker
            else
                _sdl.SetRenderDrawColor(r, 50, 200, 50, 255);  // body
            FillCell(r, bx, by);
        }
    }

    private void RenderStartMenu(Renderer* r)
    {
        const int titlePx = 10;
        const int subtitlePx = 4;
        const int glyphH = 7;

        string title = "WORM GAME";
        int titleW = MeasureText(title, titlePx);
        int titleY = WindowSize / 2 - (glyphH * titlePx) / 2 - titlePx * 8;

        _sdl.SetRenderDrawColor(r, 50, 200, 50, 255);
        DrawText(r, title, (WindowSize - titleW) / 2, titleY, titlePx);

        string prompt = "PRESS ANY KEY TO START";
        int promptW = MeasureText(prompt, subtitlePx);
        int promptY = titleY + glyphH * titlePx + titlePx * 6;

        _sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
        DrawText(r, prompt, (WindowSize - promptW) / 2, promptY, subtitlePx);

        if (_highScore > 0)
        {
            string hs = $"HIGHSCORE:{_highScore}";
            int hsW = MeasureText(hs, 3);
            int hsY = promptY + glyphH * subtitlePx + subtitlePx * 4;
            _sdl.SetRenderDrawColor(r, 220, 220, 100, 255);
            DrawText(r, hs, (WindowSize - hsW) / 2, hsY, 3);
        }
    }

    private void RenderGameOver(Renderer* r)
    {
        const int bigPx = 10;
        const int smallPx = 3;
        const int glyphH = 7;

        string gameOver = "GAME OVER";
        int gameOverW = MeasureText(gameOver, bigPx);
        int gameOverY = (WindowSize - glyphH * bigPx) / 2 - bigPx;

        _sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
        DrawText(r, gameOver, (WindowSize - gameOverW) / 2, gameOverY, bigPx);

        int row2Y = gameOverY + glyphH * bigPx + bigPx * 2;

        string stats = $"SCORE:{_score}  HIGHSCORE:{_highScore}";
        int statsW = MeasureText(stats, smallPx);
        DrawText(r, stats, (WindowSize - statsW) / 2, row2Y, smallPx);

        string playAgain = "PRESS ANY KEY TO PLAY AGAIN";
        int playAgainW = MeasureText(playAgain, smallPx);
        int row3Y = row2Y + glyphH * smallPx + smallPx * 3;

        _sdl.SetRenderDrawColor(r, 200, 200, 200, 255);
        DrawText(r, playAgain, (WindowSize - playAgainW) / 2, row3Y, smallPx);
    }

    // Text helpers
    private static int MeasureText(string text, int px) =>
        text.ToUpperInvariant()
            .Sum(c => Font.TryGetValue(c, out var g) ? (g[0].Length + 1) * px : 4 * px);

    private void DrawText(Renderer* r, string text, int x, int y, int px)
    {
        int cx = x;
        foreach (char ch in text.ToUpperInvariant())
        {
            if (!Font.TryGetValue(ch, out var glyph)) { cx += 4 * px; continue; }

            for (int row = 0; row < glyph.Length; row++)
                for (int col = 0; col < glyph[row].Length; col++)
                    if (glyph[row][col] != ' ')
                    {
                        var rect = new Rectangle<int>(cx + col * px, y + row * px, px, px);
                        _sdl.RenderFillRect(r, ref rect);
                    }

            cx += (glyph[0].Length + 1) * px;
        }
    }

    private void FillCell(Renderer* r, int gx, int gy)
    {
        var rect = new Rectangle<int>(gx * CellSize, gy * CellSize, CellSize, CellSize);
        _sdl.RenderFillRect(r, ref rect);
    }

    // High score saving/loading
    private static int LoadHighScore()
    {
        if (File.Exists(SaveFile) && int.TryParse(File.ReadAllText(SaveFile), out int s))
            return s;
        return 0;
    }

    private static void SaveHighScore(int score) =>
        File.WriteAllText(SaveFile, score.ToString());
}

public static class Program
{
    public static void Main()
    {
        using var game = new Game();
        game.Run();
    }
}
