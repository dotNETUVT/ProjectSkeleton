namespace TheAdventure;

public class Camera
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public int ViewWidth { get; private set; }
    public int ViewHeight { get; private set; }
    
    public Camera(int viewWidth, int viewHeight)
    {
        ViewWidth = viewWidth;
        ViewHeight = viewHeight;
        X = 0;
        Y = 0;
    }
    
    public void Follow(float targetX, float targetY, float worldWidth, float worldHeight)
    {
        X = targetX - ViewWidth / 2;
        Y = targetY - ViewHeight / 2;
        
        X = Math.Clamp(X, 0, worldWidth - ViewWidth);
        Y = Math.Clamp(Y, 0, worldHeight - ViewHeight);
    }
    
    public (int screenX, int screenY) WorldToScreen(float worldX, float worldY)
    {
        return ((int)(worldX - X), (int)(worldY - Y));
    }
    
    public bool IsVisible(float worldX, float worldY, int width, int height, int buffer = 50)
    {
        return (worldX + width > X - buffer &&
                worldX - buffer < X + ViewWidth &&
                worldY + height > Y - buffer &&
                worldY - buffer < Y + ViewHeight);
    }
}