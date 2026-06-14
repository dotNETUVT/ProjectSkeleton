namespace TheAdventure;

public interface IEntity
{
    void Draw(GameRenderer renderer);
}

public abstract class Entity : IEntity
{
    public abstract void Draw(GameRenderer renderer);
}
