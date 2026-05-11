namespace TheAdventure;

public interface IPickup
{
    void ApplyEffect(Player player);
    bool IsCollected { get; set; }
}