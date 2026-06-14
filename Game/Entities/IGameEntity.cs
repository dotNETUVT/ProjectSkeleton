using TheAdventure.Game.Rendering;

namespace TheAdventure.Game.Entities;

public interface IGameEntity
{
    bool IsAlive { get; }

    void Update(float deltaSeconds);

    void Render(Renderer renderer);
}
