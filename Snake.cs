namespace TheAdventure;

/// <summary>
/// Represents the snake: its body segments, current direction and movement logic.
/// The body is stored in a <see cref="LinkedList{T}"/> so that adding a new head
/// and removing the tail are both O(1) operations.
/// Sub-tick interpolation is supported via <see cref="Render(SdlRenderer, float)"/>,
/// which lerps each segment between its previous and current position for smooth visuals.
/// </summary>
public sealed class Snake : IRenderable
{
    private const int CellSize = 40;

    private readonly LinkedList<Position> _body = new();

    // Snapshot of body positions taken just before each Move() — used for lerp rendering
    private List<Position> _previousBody = new();

    private Direction _currentDirection;
    private Direction _bufferedDirection;

    private readonly (byte R, byte G, byte B) _color;

    public Position Head => _body.First!.Value;
    public IEnumerable<Position> Body => _body;
    public int Length => _body.Count;

    public Snake(Position startPos, int initialLength, Direction initialDirection,
                 (byte R, byte G, byte B) color)
    {
        _currentDirection  = initialDirection;
        _bufferedDirection = initialDirection;
        _color             = color;

        var (dx, _) = initialDirection.ToDelta();
        for (int i = 0; i < initialLength; i++)
            _body.AddLast(new Position(startPos.X - dx * i, startPos.Y));

        // Initialise previous body to match so the first frame shows no lerp artefacts
        _previousBody = _body.ToList();
    }

    /// <summary>
    /// Queues a direction change that takes effect on the next <see cref="Move"/>.
    /// Ignored when the new direction is the exact reverse of the current one.
    /// </summary>
    public void ChangeDirection(Direction newDirection)
    {
        if (!newDirection.IsOpposite(_currentDirection))
            _bufferedDirection = newDirection;
    }

    /// <summary>
    /// Returns the cell the head would move into on the next tick, without committing the move.
    /// Used by <see cref="Game"/> to check collisions before calling <see cref="Move"/>.
    /// </summary>
    public Position PeekNextHead()
    {
        Direction effective = _bufferedDirection.IsOpposite(_currentDirection)
            ? _currentDirection
            : _bufferedDirection;

        return Head.Moved(effective);
    }

    /// <summary>
    /// Advances the snake to <paramref name="newHead"/> (already collision-checked and
    /// wrapped by the caller).  Snapshots current positions first so the renderer can
    /// lerp between old and new for smooth movement.
    /// When <paramref name="grow"/> is true the tail segment is kept.
    /// </summary>
    public void Move(Position newHead, bool grow)
    {
        // Snapshot positions before the move so Render() can lerp from them
        _previousBody = _body.ToList();

        // Commit the buffered direction so PeekNextHead stays consistent
        _currentDirection = _bufferedDirection.IsOpposite(_currentDirection)
            ? _currentDirection
            : _bufferedDirection;

        _body.AddFirst(newHead);

        if (!grow)
            _body.RemoveLast();
    }

    /// <summary>Returns true if <paramref name="pos"/> is occupied by any body segment.</summary>
    public bool ContainsPosition(Position pos) => _body.Contains(pos);

    /// <summary>Renders at fully interpolated (t=1) positions — satisfies <see cref="IRenderable"/>.</summary>
    public void Render(SdlRenderer renderer) => Render(renderer, 1f);

    /// <summary>
    /// Renders the snake with sub-tick interpolation.
    /// <paramref name="t"/> is the fraction of the current tick that has elapsed (0 → 1).
    /// Each segment is drawn at a position lerped between where it was before the last
    /// tick (<c>_previousBody[i]</c>) and where it is now (<c>currentBody[i]</c>),
    /// giving pixel-smooth movement even at low tick rates.
    /// </summary>
    public void Render(SdlRenderer renderer, float t)
    {
        // LINQ: convert LinkedList to indexed list for position access
        var current = _body.ToList();

        for (int i = 0; i < current.Count; i++)
        {
            Position curr = current[i];
            // Fallback to curr when _previousBody is shorter (e.g. snake just grew)
            Position prev = i < _previousBody.Count ? _previousBody[i] : curr;

            // Lerp between previous and current grid position
            float lx = prev.X + (curr.X - prev.X) * t;
            float ly = prev.Y + (curr.Y - prev.Y) * t;

            int px = (int)(lx * CellSize);
            int py = (int)(ly * CellSize);

            var (cr, cg, cb) = _color;

            if (i == 0)
            {
                // Head: player-chosen color
                renderer.SetDrawColor(cr, cg, cb);
                renderer.FillRect(px + 1, py + 1, CellSize - 2, CellSize - 2);

                // Darker inner square for depth
                renderer.SetDrawColor((byte)(cr / 3), (byte)(cg / 3), (byte)(cb / 3));
                renderer.FillRect(px + 6, py + 6, CellSize - 12, CellSize - 12);

                // Eyes (contrasting white dots)
                renderer.SetDrawColor(230, 230, 230);
                renderer.FillRect(px + 6,             py + 6, 4, 4);
                renderer.FillRect(px + CellSize - 10, py + 6, 4, 4);
            }
            else
            {
                // Body: fade the chosen color toward dark as we go toward the tail
                float fade = Math.Max(0.3f, 1f - i * 0.06f);
                renderer.SetDrawColor(
                    (byte)(cr * fade),
                    (byte)(cg * fade),
                    (byte)(cb * fade));
                renderer.FillRect(px + 1, py + 1, CellSize - 2, CellSize - 2);

                renderer.SetDrawColor(
                    (byte)(cr * fade * 0.4f),
                    (byte)(cg * fade * 0.4f),
                    (byte)(cb * fade * 0.4f));
                renderer.FillRect(px + 5, py + 5, CellSize - 10, CellSize - 10);
            }
        }
    }
}
