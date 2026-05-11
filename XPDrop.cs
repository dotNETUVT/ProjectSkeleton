using System.Drawing;

namespace TheAdventure;

public class XPDrop : DropItem, IPickup
{
    private int _xpAmount;
    
    public XPDrop(float x, float y, int textureId, int xpAmount, int texWidth = 32, int texHeight = 32) 
        : base(x, y, textureId)
    {
        _xpAmount = xpAmount;
        Width = 16;
        Height = 16;
        TexWidth = texWidth;
        TexHeight = texHeight;
    }
    
    public bool IsCollected { get; set; } = false;
    
    public override void ApplyEffect(Player player)
    {
        player.AddXP(_xpAmount);
        IsCollected = true;
    }
    
    public int GetXPAmount() => _xpAmount;
}