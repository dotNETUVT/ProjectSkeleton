namespace ReapersBlackjack.Persistence;

// Generics + interface
public interface IRepository<T>
{
    Task<T> LoadAsync();
    Task SaveAsync(T data);
}
