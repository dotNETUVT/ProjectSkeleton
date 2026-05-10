namespace TheAdventure.Models;

public sealed class Board
{
    public int Rows { get; }
    public int Cols { get; }
    public int TotalMines { get; }
    public int FlagCount { get; private set; }
    private int RevealedCount { get; set; }

    private readonly Cell[,] _cells;
    private bool _minesPlaced;

    public Board(int rows, int cols, int mines)
    {
        Rows = rows;
        Cols = cols;
        TotalMines = mines;
        _cells = new Cell[rows, cols];

        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                _cells[r, c] = new Cell(r, c);
            }
        }
    }

    public Cell GetCell(int row, int col) => _cells[row, col];

    public IEnumerable<Cell> AllCells()
    {
        for (var r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                yield return _cells[r, c];
            }
        }
    }

    private IEnumerable<Cell> Neighbors(int row, int col)
    {
        for (int dr = -1; dr <= 1; dr++)
        for (int dc = -1; dc <= 1; dc++)
        {
            if (dr == 0 && dc == 0)
                continue;
            int nr = row + dr,
                nc = col + dc;
            if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols)
                yield return _cells[nr, nc];
        }
    }

    public void PlaceMines(int safeRow, int safeCol, Random rng)
    {
        if (_minesPlaced)
        {
            return;
        }
        _minesPlaced = true;

        var candidates = AllCells()
            .Where(c => Math.Abs(c.Row - safeRow) > 1 || Math.Abs(c.Col - safeCol) > 1)
            .ToList();

        for (var i = candidates.Count - 1; i > 0; i--)
        {
            var j = rng.Next(i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        foreach (var cell in candidates.Take(TotalMines))
            cell.HasMine = true;

        foreach (var cell in AllCells())
        {
            if (!cell.HasMine)
            {
                cell.AdjacentMines = Neighbors(cell.Row, cell.Col).Count(n => n.HasMine);
            }
        }
    }

    public int RevealFrom(int row, int col)
    {
        var cell = _cells[row, col];
        if (!cell.Reveal())
        {
            return 0;
        }

        var revealed = 1;
        RevealedCount++;

        if (cell.AdjacentMines != 0 || cell.HasMine)
        {
            return revealed;
        }

        foreach (var neighbor in Neighbors(row, col))
        {
            if (neighbor is { IsRevealed: false, IsFlagged: false, HasMine: false })
            {
                revealed += RevealFrom(neighbor.Row, neighbor.Col);
            }
        }
        return revealed;
    }

    public bool ToggleFlag(int row, int col)
    {
        var cell = _cells[row, col];
        if (cell.IsRevealed)
            return false;

        if (cell.IsFlagged)
        {
            cell.IsFlagged = false;
            FlagCount--;
        }
        else
        {
            cell.IsFlagged = true;
            FlagCount++;
        }

        return true;
    }

    public (bool hitMine, int revealed) Chord(int row, int col)
    {
        var cell = _cells[row, col];
        if (!cell.IsRevealed || cell.AdjacentMines == 0)
            return (false, 0);

        var neighborFlags = Neighbors(row, col).Count(n => n.IsFlagged);
        if (neighborFlags != cell.AdjacentMines)
            return (false, 0);

        var hitMine = false;
        var totalRevealed = 0;

        foreach (var neighbor in Neighbors(row, col))
        {
            if (neighbor.IsRevealed || neighbor.IsFlagged)
                continue;
            if (neighbor.HasMine)
            {
                neighbor.Reveal();
                RevealedCount++;
                hitMine = true;
            }
            else
            {
                totalRevealed += RevealFrom(neighbor.Row, neighbor.Col);
            }
        }

        return (hitMine, totalRevealed);
    }

    public void RevealAllMines()
    {
        foreach (var cell in AllCells().Where(c => c.HasMine))
            cell.Reveal();
    }

    public bool IsWon => RevealedCount == Rows * Cols - TotalMines;

    public void Reset()
    {
        _minesPlaced = false;
        FlagCount = 0;
        RevealedCount = 0;
        foreach (var cell in AllCells())
            cell.Reset();
    }
}
