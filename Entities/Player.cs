using TheAdventure.Map;

namespace TheAdventure.Entities;

public class Player : Entity
{
    private DungeonMap map;

    private (int rowOffset, int colOffset)? pendingMove;

    public bool HasKey { get; private set; }
    public int Steps { get; private set; }
    public double ElapsedSeconds { get; private set; }

    public Player(int row, int col, DungeonMap map) : base(row, col)
    {
        this.map = map;
    }

    public void RequestMove(int rowOffset, int colOffset)
    {
        pendingMove = (rowOffset, colOffset);
    }

    public void CollectKey()
    {
        HasKey = true;
    }

    public void Update(double elapsedMs)
    {
        // used for the score
        ElapsedSeconds = ElapsedSeconds + elapsedMs / 1000.0;

        if (pendingMove == null)
        {
            return;
        }

        var move = pendingMove.Value;
        pendingMove = null;

        int newRow = Row + move.rowOffset;
        int newCol = Col + move.colOffset;

        // don't move into walls or off the map
        if (!map.IsWalkable(newRow, newCol))
        {
            return;
        }

        Row = newRow;
        Col = newCol;
        Steps = Steps + 1;
    }

    public int CalculateScore()
    {
        int score = 10000 - Steps * 10 - (int)(ElapsedSeconds * 5);

        if (score < 1)
        {
            score = 1;
        }

        return score;
    }
}
