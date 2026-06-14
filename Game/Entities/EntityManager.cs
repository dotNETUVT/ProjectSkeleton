using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;


public sealed class EntityManager<T> where T : IGameEntity
{
    private readonly List<T> _entities = new();

    public int Count => _entities.Count;

    public IReadOnlyList<T> Items => _entities;

    public void Add(T entity) => _entities.Add(entity);

    public void Clear() => _entities.Clear();

    public void UpdateAll(float deltaSeconds)
    {
        for (int i = 0; i < _entities.Count; i++)
        {
            _entities[i].Update(deltaSeconds);
        }

        _entities.RemoveAll(static e => !e.IsAlive);
    }

    public void RenderAll(Renderer renderer)
    {
        for (int i = 0; i < _entities.Count; i++)
        {
            _entities[i].Render(renderer);
        }
    }
}
