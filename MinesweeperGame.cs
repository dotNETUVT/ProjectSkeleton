namespace TheAdventure;

public record DifficultyConfig(string Name, int MineCount, int BaseScore);

public sealed class MinesweeperGame
{
    public static readonly DifficultyConfig[] Difficulties =
    [
        new("EASY",    3,   500),
        new("MEDIUM",  5,  1500),
        new("HARD",    8,  3000),
        new("EXTREME", 10, 6000),
    ];

    public const int Cols = 5;
    public const int Rows = 5;

    private readonly DifficultyConfig _config;
    private readonly Cell[,] _board = new Cell[Rows, Cols];
    private readonly Random _rng = new();

    public GameState State   { get; private set; } = GameState.Playing;
    public int  SafeRevealed { get; private set; } = 0;
    public int  TotalSafe    => Rows * Cols - _config.MineCount;
    public bool FirstClick   { get; private set; } = true;
    public TimeSpan Elapsed  { get; private set; }
    public int  Score        { get; private set; }
    public int  MineCount    => _config.MineCount;
    public string DifficultyName => _config.Name;
    public string PlayerName { get; }

    public Cell GetCell(int row, int col) => _board[row, col];

    public MinesweeperGame(string playerName, DifficultyConfig config)
    {
        PlayerName = playerName;
        _config    = config;
        InitBoard(-1, -1);
    }

    private void InitBoard(int safeRow, int safeCol)
    {
        var mines = Enumerable.Range(0, Rows * Cols)
            .Where(i => i != safeRow * Cols + safeCol)
            .OrderBy(_ => _rng.Next())
            .Take(_config.MineCount)
            .ToHashSet();

        for (int r = 0; r < Rows; r++)
        for (int c = 0; c < Cols; c++)
            _board[r, c] = new Cell { IsMine = mines.Contains(r * Cols + c) };
    }

    public void HandleClick(int pixelX, int pixelY, MouseButton button)
    {
        if (State != GameState.Playing) return;
        if (!TryGetCell(pixelX, pixelY, out int row, out int col)) return;

        var cell = _board[row, col];
        if (cell.IsRevealed) return;

        if (FirstClick)
        {
            FirstClick = false;
            InitBoard(row, col);
        }

        cell = _board[row, col];

        if (cell.IsMine)
        {
            cell.IsRevealed = true;
            _board[row, col] = cell;
            RevealAll();
            State = GameState.Lost;
            return;
        }

        cell.IsRevealed = true;
        _board[row, col] = cell;
        SafeRevealed++;

        if (SafeRevealed == TotalSafe)
        {
            RevealAll();
            int secs = (int)Elapsed.TotalSeconds;
            Score = Math.Max(_config.BaseScore / 2,
                             _config.BaseScore - secs * _config.MineCount * 3);
            State = GameState.Won;
        }
    }

    public void FinishEarly()
    {
        if (State != GameState.Playing || SafeRevealed == 0) return;
        RevealAll();
        int secs = (int)Elapsed.TotalSeconds;
        Score = Math.Max(0,
            (int)(_config.BaseScore * (float)SafeRevealed / TotalSafe) - secs * _config.MineCount);
        State = GameState.Won;
    }

    public static bool TryGetCell(int px, int py, out int row, out int col)
    {
        int boardX = px - GameRenderer.BoardOffsetX;
        int boardY = py - GameRenderer.BoardOffsetY;
        col = boardX / GameRenderer.CellSize;
        row = boardY / GameRenderer.CellSize;
        return col >= 0 && col < Cols && row >= 0 && row < Rows;
    }

    private void RevealAll()
    {
        for (int r = 0; r < Rows; r++)
        for (int c = 0; c < Cols; c++)
        {
            var cell = _board[r, c];
            cell.IsRevealed = true;
            _board[r, c] = cell;
        }
    }

    public void Update(TimeSpan delta)
    {
        if (State == GameState.Playing && !FirstClick)
            Elapsed += delta;
    }
}
