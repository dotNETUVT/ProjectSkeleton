using System.Drawing;

namespace TheAdventure;

public abstract class DropItem : GameObject
{
    public float X, Y;
    public int Width = 32, Height = 32;
    public int TextureId { get; set; }
    public Animation? Animation { get; set; }
    public int CurrentFrame { get; protected set; }
    
    public int TexWidth { get; set; }
    public int TexHeight { get; set; }
    
    public DropItem(float x, float y, int textureId)
    {
        X = x;
        Y = y;
        TextureId = textureId;
        IsAlive = true;
    }
    
    public virtual void Update(float dt)
    {
        Animation?.Update(dt);
        if (Animation != null)
            TextureId = Animation.GetCurrentFrame();
    }
    
    public virtual void ApplyEffect(Player player)
    {
    }
    
    public Rectangle GetBounds()
    {
        return new Rectangle((int)X, (int)Y, Width, Height);
    }
}