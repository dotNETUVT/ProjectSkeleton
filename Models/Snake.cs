namespace TheAdventure.Models;

public class Snake : IGameEntity
{
    private LinkedList<GridPosition> _segments;
    private Queue<Direction> _nextDirections;
    private Direction _currentDirection;

    public Snake(GridPosition start, int initialLength, Direction startDirection)
    {
        _segments = new LinkedList<GridPosition>();
        _nextDirections = new Queue<Direction>();
        _currentDirection = startDirection;

        Direction backward = GetOpposite(startDirection);
        GridPosition pos = start;
        _segments.AddLast(pos);
        for (int i = 1; i < initialLength; i++)
        {
            pos = pos.Move(backward);
            _segments.AddLast(pos);
        }
    }

    public GridPosition Head { get { return _segments.First!.Value; } }
    public int Length { get { return _segments.Count; } }
    public Direction CurrentDirection { get { return _currentDirection; } }
    public IEnumerable<GridPosition> Segments { get { return _segments; } }

    public void Steer(Direction newDirection)
    {
        Direction reference;
        if (_nextDirections.Count > 0)
        {
            reference = _nextDirections.Last();
        }
        else
        {
            reference = _currentDirection;
        }

        if (newDirection == reference) return;
        if (newDirection == GetOpposite(reference)) return;

        _nextDirections.Enqueue(newDirection);
    }

    public GridPosition PeekNextHead()
    {
        Direction next;
        if (_nextDirections.Count > 0)
        {
            next = _nextDirections.Peek();
        }
        else
        {
            next = _currentDirection;
        }
        return Head.Move(next);
    }

    public GridPosition Step(bool grow)
    {
        if (_nextDirections.Count > 0)
        {
            _currentDirection = _nextDirections.Dequeue();
        }

        GridPosition newHead = Head.Move(_currentDirection);
        _segments.AddFirst(newHead);

        if (!grow)
        {
            _segments.RemoveLast();
        }

        return newHead;
    }

    public bool HeadCollidesWithBody()
    {
        var first = true;
        foreach (var segment in _segments)
        {
            if (first)
            {
                first = false;
                continue;
            }
            if (segment == Head) return true;
        }
        return false;
    }

    public void Update(double deltaMs)
    {
    }

    public void Render(GameRenderer renderer, GameBoard board)
    {
        byte headR = 0x33, headG = 0x4F, headB = 0xB5;
        byte bodyR = 0x46, bodyG = 0x66, bodyB = 0xD6;

        bool isHead = true;
        foreach (GridPosition segment in _segments)
        {
            var pixel = board.ToPixel(segment);
            int inset = 2;
            int size = board.CellSize - inset * 2;

            if (isHead)
            {
                renderer.FillRect(pixel.X + inset, pixel.Y + inset, size, size, headR, headG, headB);
            }
            else
            {
                renderer.FillRect(pixel.X + inset, pixel.Y + inset, size, size, bodyR, bodyG, bodyB);
            }
            isHead = false;
        }
    }

    private static Direction GetOpposite(Direction d)
    {
        if (d == Direction.Up) return Direction.Down;
        if (d == Direction.Down) return Direction.Up;
        if (d == Direction.Left) return Direction.Right;
        return Direction.Left;
    }
}