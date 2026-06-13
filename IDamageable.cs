namespace TheAdventure;

public interface IDamageable
{
    bool IsDead { get; }

    void TakeDamage(double amount);
}
