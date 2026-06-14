namespace TheAdventure;

public sealed class Snake : Entity
{
    private readonly List<Point> _body = new();

    public Direction Heading { get; private set; }

    public IReadOnlyList<Point> Body => _body;

    public Point Head => _body[0];

    public Snake(Point start)
    {
        _body.Add(start);
        Heading = Direction.Right;
    }

    public void TurnTo(Direction direction)
    {
        if (IsOpposite(Heading, direction))
        {
            return;
        }

        Heading = direction;
    }

    public Point NextHead() => Heading switch
    {
        Direction.Up => new Point(Head.X, Head.Y - 1),
        Direction.Down => new Point(Head.X, Head.Y + 1),
        Direction.Left => new Point(Head.X - 1, Head.Y),
        Direction.Right => new Point(Head.X + 1, Head.Y),
        _ => Head
    };

    public void MoveTo(Point newHead, bool grow)
    {
        _body.Insert(0, newHead);
        if (!grow)
        {
            _body.RemoveAt(_body.Count - 1);
        }
    }

    public bool Contains(Point point) => _body.Any(part => part == point);

    private static bool IsOpposite(Direction a, Direction b) => (a, b) switch
    {
        (Direction.Up, Direction.Down) => true,
        (Direction.Down, Direction.Up) => true,
        (Direction.Left, Direction.Right) => true,
        (Direction.Right, Direction.Left) => true,
        _ => false
    };

    public override void Draw(GameRenderer renderer)
    {
        foreach (var part in _body)
        {
            renderer.FillCell(part.X, part.Y, 0, 200, 0);
        }

        renderer.FillCell(Head.X, Head.Y, 120, 255, 120);
    }
}
