using Silk.NET.SDL;

namespace TheAdventure;

public interface IEntity
{
    float X { get; set; }
    float Y { get; set; }
    int Width { get; }
    int Height { get; }
    bool IsActive { get; set; }

    void Update(double deltaTime);
    unsafe void Render(Sdl sdl, Renderer* renderer);
}
