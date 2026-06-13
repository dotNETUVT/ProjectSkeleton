namespace TheAdventure;

/// <summary>
/// Orchestrates the entire Snake game session.
/// Owns a <see cref="Snake"/> and a <see cref="Food"/> instance,
/// runs the fixed-timestep game tick, and delegates rendering.
/// Implements <see cref="IDisposable"/> to release the <see cref="HighScoreManager"/>.
/// </summary>
public sealed class Game : IDisposable
{
    // ── Grid / rendering constants ────────────────────────────────────────
    private const int GridWidth  = 20;
    private const int GridHeight = 16;  // 16 * 40 = 640 px tall
    private const int CellSize   = 40;

    // ── Post-game overlay menu layout (pixels) ────────────────────────────
    private const int PanelX         = 200, PanelY    = 175, PanelW  = 400, PanelH  = 290;
    private const int BtnY           = 368, BtnH      = 50;
    private const int PlayAgainBtnX  = 215, PlayAgainBtnW = 155;
    private const int HomeBtnX       = 430, HomeBtnW      = 130;

    // ── Game-balance constants ────────────────────────────────────────────
    private const int InitialSnakeLength = 3;
    private const int WinScore           = 30;   // eat this many to win
    private const int BaseTickMs         = 120;  // ms between snake moves at the start
    private const int MinTickMs          = 45;   // fastest the snake can go
    private const int SpeedGainMs        = 15;   // ms shaved off per level
    private const int LevelEvery         = 3;    // points between speed-ups

    // ── Mutable game state ────────────────────────────────────────────────
    private Snake         _snake;
    private readonly Food _food;
    private GamePhase     _phase;
    private int           _score;
    private int           _highScore;
    private int           _currentTickMs;
    private TimeSpan      _timeSinceLastTick;

    // ── Services ──────────────────────────────────────────────────────────
    private readonly SdlRenderer      _renderer;
    private readonly HighScoreManager _highScoreManager;
    private readonly PlayerProfile    _profile;
    private bool _disposed;

    /// <summary>Set once the player clicks a menu button after dying or winning.</summary>
    public GameResult Result { get; private set; } = GameResult.None;

    public Game(SdlRenderer renderer, int initialHighScore, PlayerProfile profile)
    {
        _renderer         = renderer;
        _highScore        = initialHighScore;
        _highScoreManager = new HighScoreManager("highscore.json");
        _profile          = profile;

        _snake = CreateSnake();
        _food  = new Food(GridWidth, GridHeight, _snake.Body, _profile.FoodColor);

        _phase            = GamePhase.Playing;
        _currentTickMs    = BaseTickMs;
        _timeSinceLastTick = TimeSpan.Zero;
    }

    // ── Public API (called once per frame by Program.Main) ─────────────────

    public void HandleInput(Direction? direction)
    {
        if (direction is null || _phase != GamePhase.Playing) return;
        _snake.ChangeDirection(direction.Value);
    }

    /// <summary>
    /// Checks whether the click lands on one of the post-game menu buttons
    /// and sets <see cref="Result"/> accordingly.
    /// </summary>
    public void HandleMouseClick(int x, int y)
    {
        if (_phase is not (GamePhase.GameOver or GamePhase.Win)) return;

        if (InBtn(x, y, PlayAgainBtnX, BtnY, PlayAgainBtnW, BtnH))
            Result = GameResult.Restart;
        else if (InBtn(x, y, HomeBtnX, BtnY, HomeBtnW, BtnH))
            Result = GameResult.Home;
    }

    private static bool InBtn(int mx, int my, int x, int y, int w, int h) =>
        mx >= x && mx < x + w && my >= y && my < y + h;

    public void Update(TimeSpan elapsed)
    {
        if (_phase != GamePhase.Playing) return;

        _timeSinceLastTick += elapsed;
        if (_timeSinceLastTick.TotalMilliseconds < _currentTickMs) return;
        _timeSinceLastTick -= TimeSpan.FromMilliseconds(_currentTickMs);

        var nextHead = _snake.PeekNextHead();

        // ── Wrap around walls instead of dying ────────────────────────────
        nextHead = new Position(
            ((nextHead.X % GridWidth)  + GridWidth)  % GridWidth,
            ((nextHead.Y % GridHeight) + GridHeight) % GridHeight
        );

        // ── Collision: self (LINQ Skip skips the current head) ─────────────
        if (_snake.Body.Skip(1).Any(p => p == nextHead))
        {
            EndGame(win: false);
            return;
        }

        bool ateFood = nextHead == _food.Position;
        _snake.Move(nextHead, ateFood);

        if (!ateFood) return;

        _score++;

        if (_score >= WinScore)
        {
            EndGame(win: true);
            return;
        }

        _food.Respawn(GridWidth, GridHeight, _snake.Body);

        if (_score % LevelEvery == 0)
            _currentTickMs = Math.Max(MinTickMs, _currentTickMs - SpeedGainMs);
    }

    public void Render()
    {
        float t = (float)Math.Clamp(
            _timeSinceLastTick.TotalMilliseconds / _currentTickMs, 0.0, 1.0);

        // ── Background ────────────────────────────────────────────────────
        _renderer.SetDrawColor(15, 30, 15);
        _renderer.Clear();

        // ── Grid lines ────────────────────────────────────────────────────
        _renderer.SetDrawColor(22, 44, 22);
        for (int x = 0; x <= GridWidth; x++)
            _renderer.DrawLine(x * CellSize, 0, x * CellSize, GridHeight * CellSize - 1);
        for (int y = 0; y <= GridHeight; y++)
            _renderer.DrawLine(0, y * CellSize, GridWidth * CellSize - 1, y * CellSize);

        // ── Entities ──────────────────────────────────────────────────────
        _food.Render(_renderer);
        _snake.Render(_renderer, t);

        // ── Post-game overlay menu ─────────────────────────────────────────
        if (_phase is GamePhase.GameOver or GamePhase.Win)
            RenderMenu();

        // ── Window-title HUD (only while playing) ─────────────────────────
        if (_phase == GamePhase.Playing)
        {
            int level = (_score / LevelEvery) + 1;
            _renderer.SetWindowTitle(
                $"{_profile.SnakeName}  |  Score: {_score}  Hi: {_highScore}  Level: {level}  — Arrows / WASD");
        }

        _renderer.Present();
    }

    private void RenderMenu()
    {
        bool isWin = _phase == GamePhase.Win;

        // ── Semi-transparent dark overlay ─────────────────────────────────
        _renderer.SetBlendMode(true);
        _renderer.SetDrawColor(0, 0, 0, 160);
        _renderer.FillRect(0, 0, GridWidth * CellSize, GridHeight * CellSize);
        _renderer.SetBlendMode(false);

        // ── Panel background ──────────────────────────────────────────────
        _renderer.SetDrawColor(28, 28, 45);
        _renderer.FillRect(PanelX, PanelY, PanelW, PanelH);

        // Panel border (win = green, lose = red)
        (byte pr, byte pg, byte pb) = isWin ? ((byte)50, (byte)210, (byte)80) : ((byte)210, (byte)50, (byte)50);
        _renderer.SetDrawColor(pr, pg, pb);
        for (int i = 0; i < 3; i++)
            _renderer.DrawRect(PanelX + i, PanelY + i, PanelW - i * 2, PanelH - i * 2);

        // ── Title ─────────────────────────────────────────────────────────
        string title  = isWin ? "YOU WIN!" : "GAME OVER";
        int    titleX = PanelX + (PanelW - PixelFont.MeasureWidth(title, 3)) / 2;
        PixelFont.DrawText(_renderer, title, titleX, PanelY + 22, (pr, pg, pb), 3);

        // ── Score lines ───────────────────────────────────────────────────
        string scoreLine = $"{_profile.SnakeName}: {_score} PTS";
        int    scoreX    = PanelX + (PanelW - PixelFont.MeasureWidth(scoreLine, 2)) / 2;
        PixelFont.DrawText(_renderer, scoreLine, scoreX, PanelY + 88, (220, 220, 240), 2);

        bool newHi = _score > 0 && _score >= _highScore;
        if (newHi)
            PixelFont.DrawText(_renderer, "NEW HIGH SCORE!",
                PanelX + (PanelW - PixelFont.MeasureWidth("NEW HIGH SCORE!", 2)) / 2,
                PanelY + 116, (255, 220, 50), 2);
        else
        {
            string hiLine = $"BEST: {_highScore} PTS";
            PixelFont.DrawText(_renderer, hiLine,
                PanelX + (PanelW - PixelFont.MeasureWidth(hiLine, 2)) / 2,
                PanelY + 116, (160, 160, 190), 2);
        }

        // ── Separator line ────────────────────────────────────────────────
        _renderer.SetDrawColor(60, 60, 90);
        _renderer.DrawLine(PanelX + 20, BtnY - 16, PanelX + PanelW - 20, BtnY - 16);

        // ── PLAY AGAIN button ─────────────────────────────────────────────
        _renderer.SetDrawColor(35, 140, 60);
        _renderer.FillRect(PlayAgainBtnX, BtnY, PlayAgainBtnW, BtnH);
        _renderer.SetDrawColor(70, 200, 100);
        _renderer.DrawRect(PlayAgainBtnX, BtnY, PlayAgainBtnW, BtnH);
        PixelFont.DrawText(_renderer, "PLAY AGAIN",
            PlayAgainBtnX + (PlayAgainBtnW - PixelFont.MeasureWidth("PLAY AGAIN", 2)) / 2,
            BtnY + 17, (255, 255, 255), 2);

        // ── HOME button ───────────────────────────────────────────────────
        _renderer.SetDrawColor(50, 50, 110);
        _renderer.FillRect(HomeBtnX, BtnY, HomeBtnW, BtnH);
        _renderer.SetDrawColor(100, 100, 180);
        _renderer.DrawRect(HomeBtnX, BtnY, HomeBtnW, BtnH);
        PixelFont.DrawText(_renderer, "HOME",
            HomeBtnX + (HomeBtnW - PixelFont.MeasureWidth("HOME", 2)) / 2,
            BtnY + 17, (220, 220, 255), 2);
    }

    // ── Private helpers ───────────────────────────────────────────────────

    private Snake CreateSnake() =>
        new Snake(new Position(GridWidth / 2, GridHeight / 2),
                  InitialSnakeLength, Direction.Right, _profile.SnakeColor);

    private void EndGame(bool win)
    {
        _phase = win ? GamePhase.Win : GamePhase.GameOver;
        _ = TrySaveHighScoreAsync();
    }

    private void Restart()
    {
        _snake             = CreateSnake();
        _food.Respawn(GridWidth, GridHeight, _snake.Body);  // color already stored in _food
        _phase             = GamePhase.Playing;
        _score             = 0;
        _currentTickMs     = BaseTickMs;
        _timeSinceLastTick = TimeSpan.Zero;
    }

    private async Task TrySaveHighScoreAsync()
    {
        if (_score <= _highScore) return;
        _highScore = _score;
        await _highScoreManager.SaveHighScoreAsync(_highScore).ConfigureAwait(false);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _highScoreManager.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
