namespace HarvestRush.Interfaces;

public interface ISaveable
{
    Task<int> LoadAsync();

    Task SaveAsync(int highScore);
}
