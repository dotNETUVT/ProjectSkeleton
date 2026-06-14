// AI-generated
namespace HarvestRush.Rendering;

public interface IRenderer
{
    bool TryDrawSprite(string name, int x, int y, int w, int h);
    bool TryDrawSprite(string name, int x, int y, int w, int h, byte alpha);
    void FillRect(int x, int y, int w, int h, Rgba color);
    void DrawRect(int x, int y, int w, int h, Rgba color, int thickness = 2);
    void DrawText(string text, int x, int y, int pixelSize, Rgba color);
    int MeasureText(string text, int pixelSize);
}
// end AI-generated
