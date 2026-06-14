using Silk.NET.SDL;

namespace TheAdventure;

public interface IGameObject
{
    int X { get; set; }
    int Y { get; set; }
    unsafe void Render(Sdl sdl, Renderer* renderer);
}