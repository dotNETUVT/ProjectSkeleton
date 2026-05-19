namespace DungeonSnake.Game;

public interface IHighScoreStore
{
    Task<int> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(int highScore, CancellationToken cancellationToken = default);
}
