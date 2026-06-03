using TheAdventure.Game.Entities;

namespace TheAdventure.Game.Managers;

// AI-assisted: the generic constraint pattern (where T : IEntity) and the LINQ collision
// query were suggested by gpt. I adapted the structure to fit the game's needs.
public sealed class EntityManager<T> where T : IEntity
{
    private readonly List<T> _entities = new();

    public IReadOnlyList<T> All => _entities;

    public void Add(T entity) => _entities.Add(entity);

    public void Update(float deltaSeconds)
    {
        foreach (var e in _entities) e.Update(deltaSeconds);
        _entities.RemoveAll(e => e.IsExpired);
    }

    public void Clear() => _entities.Clear();

    public IEnumerable<T> GetColliding(float x, float y, int w, int h) =>
        _entities.Where(e => e.X < x + w && e.X + e.Width > x &&
                              e.Y < y + h && e.Y + e.Height > y);
}
