// AI-generated
using System.Threading;

namespace TheAdventure;

public abstract class GameEntity : IRenderable
{
    private static int _nextId = -1;

    protected GameEntity(GridPosition position)
    {
        Id = Interlocked.Increment(ref _nextId);
        Position = position;
    }

    public int Id { get; }
    public GridPosition Position { get; protected set; }
    public bool IsActive { get; protected set; } = true;

    public abstract void Render(GameRenderer renderer, RenderContext context);
}
// end AI-generated
