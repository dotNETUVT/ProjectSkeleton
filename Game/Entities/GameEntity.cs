using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;


public abstract class GameEntity : IGameEntity
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public bool IsAlive { get; protected set; } = true;

    protected GameEntity(float x, float y)
    {
        X = x;
        Y = y;
    }

    public void Update(float deltaSeconds)
    {
        if (!IsAlive)
        {
            return;
        }
        OnUpdate(deltaSeconds);
    }

    public void Render(Renderer renderer)
    {
        if (!IsAlive)
        {
            return;
        }
        OnRender(renderer);
    }

    protected abstract void OnUpdate(float deltaSeconds);
    protected abstract void OnRender(Renderer renderer);

    public void Kill() => IsAlive = false;
}
