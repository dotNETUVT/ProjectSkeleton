using System.Drawing;

namespace TheAdventure;

public class HealthDrop : DropItem, IPickup
{
    private int _healAmount;
    
    public HealthDrop(float x, float y, int textureId, int healAmount = 10, int texWidth = 32, int texHeight = 32) 
        : base(x, y, textureId)
    {
        _healAmount = healAmount;
        Width = 24;
        Height = 24;
        TexWidth = texWidth;
        TexHeight = texHeight;
    }
    
    public bool IsCollected { get; set; } = false;
    
    public override void ApplyEffect(Player player)
    {
        player.Health = Math.Min(player.Health + _healAmount, player.MaxHealth);
        IsCollected = true;
    }
}