namespace TheAdventure.Models;

public struct GridPosition : IEquatable<GridPosition>
{
    public int Column { get; set; }
    public int Row { get; set; }

    public GridPosition(int column, int row)
    {
        Column = column;
        Row = row;
    }

    public GridPosition Move(Direction direction)
    {
        if (direction == Direction.Up)
        {
            return new GridPosition(Column, Row - 1);
        }
        if (direction == Direction.Down)
        {
            return new GridPosition(Column, Row + 1);
        }
        if (direction == Direction.Left)
        {
            return new GridPosition(Column - 1, Row);
        }
        if (direction == Direction.Right)
        {
            return new GridPosition(Column + 1, Row);
        }
        return this;
    }

    public bool Equals(GridPosition other)
    {
        return Column == other.Column && Row == other.Row;
    }

    public override bool Equals(object? obj)
    {
        if (obj is GridPosition other)
        {
            return Equals(other);
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Column, Row);
    }

    public static bool operator ==(GridPosition a, GridPosition b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(GridPosition a, GridPosition b)
    {
        return !a.Equals(b);
    }
}