using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public interface IGameEntity
{
    Rectangle<int> Bounds { get; }
    void Update(float deltaTime);
    void Render(Sdl sdl, IntPtr renderer);
}
