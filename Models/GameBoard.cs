namespace TheAdventure.Models;

public class GameBoard
{
    private readonly int _columns;
    private readonly int _rows;
    private readonly int _cellSize;
    private readonly int _offsetX;
    private readonly int _offsetY;

    public GameBoard(int columns, int rows, int cellSize, int offsetX, int offsetY)
    {
        _columns = columns;
        _rows = rows;
        _cellSize = cellSize;
        _offsetX = offsetX;
        _offsetY = offsetY;
    }

    public int Columns { get { return _columns; } }
    public int Rows { get { return _rows; } }
    public int CellSize { get { return _cellSize; } }
    public int OffsetX { get { return _offsetX; } }
    public int OffsetY { get { return _offsetY; } }

    public int PixelWidth { get { return _columns * _cellSize; } }
    public int PixelHeight { get { return _rows * _cellSize; } }

    public bool Contains(GridPosition pos)
    {
        if (pos.Column < 0) return false;
        if (pos.Column >= _columns) return false;
        if (pos.Row < 0) return false;
        if (pos.Row >= _rows) return false;
        return true;
    }

    public (int X, int Y) ToPixel(GridPosition pos)
    {
        int x = _offsetX + pos.Column * _cellSize;
        int y = _offsetY + pos.Row * _cellSize;
        return (x, y);
    }
}