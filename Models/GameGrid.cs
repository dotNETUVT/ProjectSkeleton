namespace TheAdventure.Models;

public enum MineGridStatus
{
    Running,
    Lost,
    Won
}

public enum RevealResult
{
    None,
    Safe,
    Bomb,
    Won,
    Lost
}

public class GameGrid
{
    public const int Size = 16;
    public const int BombCount = 40;

    public GridCell[,] Cells { get; } = new GridCell[Size,Size];
    public MineGridStatus Status { get; private set; } = MineGridStatus.Running;

    private bool _bombsGenerated;
    private readonly Random _random = new();

    public GameGrid()
    {
        for (int r=0;r<Size;r++)
            for (int c=0;c<Size;c++)
                Cells[r,c] = new GridCell();
    }

    // 🔥 NEW: main reveal method with mode
    public RevealResult Reveal(int row,int col,bool heroMode)
    {
        if (!IsValid(row,col) || Status!=MineGridStatus.Running)
            return RevealResult.None;

        GridCell cell = Cells[row,col];

        if (cell.IsFlagged || cell.IsRevealed)
            return RevealResult.None;

        if (!_bombsGenerated)
        {
            GenerateBombs(row,col);
            CalculateNumbers();
            _bombsGenerated = true;
        }

        // 💣 bomb case
        if (cell.HasBomb)
        {
            if (heroMode)
            {
                cell.IsExplodedBomb = true;
                Status = MineGridStatus.Lost;
                RevealBoardAfterLoss();
                return RevealResult.Lost;
            }
            else
            {
                cell.IsCatTriggeredBomb = true;
                cell.IsRevealed = true;
                return RevealResult.Bomb;
            }
        }

        // ✅ safe case
        RevealSafeArea(row,col);
        CheckWin();

        if (Status==MineGridStatus.Won)
            return RevealResult.Won;

        return RevealResult.Safe;
    }

    public void ToggleFlag(int row,int col)
    {
        if (!IsValid(row,col) || Status!=MineGridStatus.Running)
            return;

        GridCell cell = Cells[row,col];

        if (cell.IsRevealed)
            return;

        cell.IsFlagged = !cell.IsFlagged;
    }

    private void GenerateBombs(int firstRow,int firstCol)
    {
        int placed = 0;

        while (placed<BombCount)
        {
            int r = _random.Next(Size);
            int c = _random.Next(Size);

            if (Cells[r,c].HasBomb)
                continue;

            // protect first click + neighbors
            if (Math.Abs(r-firstRow)<=1 && Math.Abs(c-firstCol)<=1)
                continue;

            Cells[r,c].HasBomb = true;
            placed++;
        }
    }

    private void CalculateNumbers()
    {
        for (int r=0;r<Size;r++)
        {
            for (int c=0;c<Size;c++)
            {
                if (Cells[r,c].HasBomb)
                    continue;

                int count = 0;

                foreach ((int nr,int nc) in GetNeighbors(r,c))
                    if (Cells[nr,nc].HasBomb)
                        count++;

                Cells[r,c].NearbyBombs = count;
            }
        }
    }

    private void RevealSafeArea(int row,int col)
    {
        Queue<(int Row,int Col)> queue = new();
        queue.Enqueue((row,col));

        while (queue.Count>0)
        {
            (int r,int c) = queue.Dequeue();

            if (!IsValid(r,c))
                continue;

            GridCell cell = Cells[r,c];

            if (cell.IsRevealed || cell.IsFlagged || cell.HasBomb)
                continue;

            cell.IsRevealed = true;

            if (cell.NearbyBombs!=0)
                continue;

            foreach ((int nr,int nc) in GetNeighbors(r,c))
            {
                GridCell next = Cells[nr,nc];

                if (!next.IsRevealed && !next.IsFlagged && !next.HasBomb)
                    queue.Enqueue((nr,nc));
            }
        }
    }

    private void RevealBoardAfterLoss()
    {
        for (int r=0;r<Size;r++)
        {
            for (int c=0;c<Size;c++)
            {
                GridCell cell = Cells[r,c];

                if (!cell.HasBomb)
                {
                    cell.IsFlagged = false;
                    cell.IsRevealed = true;
                }
            }
        }
    }

    private void CheckWin()
    {
        for (int r=0;r<Size;r++)
        {
            for (int c=0;c<Size;c++)
            {
                GridCell cell = Cells[r,c];

                if (!cell.HasBomb && !cell.IsRevealed)
                    return;
            }
        }

        Status = MineGridStatus.Won;
    }

    private IEnumerable<(int Row,int Col)> GetNeighbors(int row,int col)
    {
        for (int r=row-1;r<=row+1;r++)
            for (int c=col-1;c<=col+1;c++)
                if (!(r==row && c==col) && IsValid(r,c))
                    yield return (r,c);
    }

    private bool IsValid(int row,int col)
    {
        return row>=0 && row<Size && col>=0 && col<Size;
    }
}