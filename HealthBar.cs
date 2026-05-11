using System.Drawing;

namespace TheAdventure;

public class HealthBar
{
    private int _frameTextureId;
    private int _frameX, _frameY, _frameW, _frameH;
    private int _fillX, _fillY, _fillW, _fillH;
    
    public HealthBar(int frameTextureId, 
                     int frameX, int frameY, int frameW, int frameH,
                     int fillX, int fillY, int fillW, int fillH)
    {
        _frameTextureId = frameTextureId;
        _frameX = frameX; _frameY = frameY; _frameW = frameW; _frameH = frameH;
        _fillX = fillX; _fillY = fillY; _fillW = fillW; _fillH = fillH;
    }
    
    public void Draw(GameRenderer renderer, int currentHealth, int maxHealth)
    {
        float percent = (float)currentHealth / maxHealth;
        int currentFillWidth = (int)(_fillW * percent);
        if (currentFillWidth < 0) currentFillWidth = 0;
        if (currentFillWidth > _fillW) currentFillWidth = _fillW;
        
        if (currentFillWidth > 0)
        {
            renderer.DrawFilledRect(_fillX, _fillY, currentFillWidth, _fillH, 255, 0, 0, 255);
        }
        
        if (_frameTextureId != -1)
        {
            renderer.DrawTexture(_frameTextureId, _frameX, _frameY, _frameW, _frameH);
        }
        else
        {
            renderer.DrawRect(_frameX, _frameY, _frameW, _frameH, 200, 200, 200, 255);
        }
    }
}