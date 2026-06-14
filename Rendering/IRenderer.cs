namespace TheAdventure.Rendering;

///RGBA colour
public readonly record struct Rgba(byte R, byte G, byte B, byte A = 255);

/// minimal drawing surface the game knows about
public interface IRenderer
{
    void Clear(Rgba color);
    void FillRect(int x, int y, int width, int height, Rgba color);
    void Present();
}
