namespace TheAdventure.Models;

public interface IGameEntity
{
    void Update(double deltaMs);
    void Render(GameRenderer renderer, GameBoard board);
}