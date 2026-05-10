namespace TheAdventure;

public enum GamePhase
{
    Menu,
    Playing,
    Won,
    Lost,
}

public enum Difficulty
{
    Easy,
    Medium,
    Hard,
}

public interface IRenderable
{
    void Render(GameRenderer renderer);
}

public interface IUpdatable
{
    void Update(double deltaMs);
}
