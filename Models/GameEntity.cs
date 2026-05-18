namespace TheAdventure.Models;

public abstract class GameEntity : IGameEntity
{
    private GridPosition _position;

    protected GameEntity(GridPosition position)
    {
        _position = position;
    }

    public GridPosition Position
    {
        get { return _position; }
        set { _position = value; }
    }

    public virtual void Update(double deltaMs)
    {
    }

    public abstract void Render(GameRenderer renderer, GameBoard board);
}