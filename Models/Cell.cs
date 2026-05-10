namespace TheAdventure.Models;

public sealed class Cell(int row, int col)
{
    public bool HasMine { get; set; }
    public bool IsRevealed { get; private set; }
    public bool IsFlagged { get; set; }
    public int AdjacentMines { get; set; }
    public int Row { get; } = row;
    public int Col { get; } = col;

    public bool Reveal()
    {
        if (IsRevealed || IsFlagged)
        {
            return false;
        }
        IsRevealed = true;
        return true;
    }

    public void Reset()
    {
        HasMine = false;
        IsRevealed = false;
        IsFlagged = false;
        AdjacentMines = 0;
    }
}
