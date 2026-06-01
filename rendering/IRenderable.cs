using Silk.NET.SDL;

namespace TheAdventure;

public interface IRenderable
{
    void Render(SdlWrapper wrapper, int windowWidth, int windowHeight);
}