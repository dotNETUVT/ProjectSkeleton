using System.Threading;

namespace TheAdventure.Models;

public abstract class GameObject
{
    private static int _nextId = -1;

    public int Id { get; }

    protected GameObject()
    {
        Id = Interlocked.Increment(ref _nextId);
    }
}