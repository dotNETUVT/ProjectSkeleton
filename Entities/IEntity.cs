namespace TheAdventure.Entities;

// common stuff that both the player and the monsters need
public interface IEntity
{
    int Row { get; }
    int Col { get; }
    bool IsAlive { get; }
}


public abstract class Entity : IEntity
{
    public int Row { get; protected set; }
    public int Col { get; protected set; }
    public bool IsAlive { get; protected set; } = true;

    protected Entity(int row, int col)
    {
        Row = row;
        Col = col;
    }

    // distance helper
    public int ManhattanDistanceTo(IEntity other)
    {
        int rowDiff = Math.Abs(Row - other.Row);
        int colDiff = Math.Abs(Col - other.Col);
        return rowDiff + colDiff;
    }
}
