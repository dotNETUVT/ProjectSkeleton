namespace TheAdventure.Map;


public enum TileType
{
    Wall,
    Floor,
    Key,
    Exit,
}


public class Grid<T>
{
    private T[,] cells;

    public int Rows { get; }
    public int Cols { get; }

    public Grid(int rows, int cols, T defaultValue = default!)
    {

        if (rows <= 0 || cols <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rows), "rows and cols must be > 0");
        }

        Rows = rows;
        Cols = cols;
        cells = new T[rows, cols];


        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                cells[row, col] = defaultValue;
            }
        }
    }


    public T this[int row, int col]
    {
        get
        {
            CheckBounds(row, col);
            return cells[row, col];
        }
        set
        {
            CheckBounds(row, col);
            cells[row, col] = value;
        }
    }

    public bool InBounds(int row, int col)
    {
        if (row < 0 || col < 0)
        {
            return false;
        }
        if (row >= Rows || col >= Cols)
        {
            return false;
        }
        return true;
    }

    private void CheckBounds(int row, int col)
    {
        if (row < 0 || row >= Rows)
        {
            throw new ArgumentOutOfRangeException(nameof(row), "row out of range");
        }
        if (col < 0 || col >= Cols)
        {
            throw new ArgumentOutOfRangeException(nameof(col), "col out of range");
        }
    }
}
