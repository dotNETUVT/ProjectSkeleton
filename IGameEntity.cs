using Silk.NET.SDL;

namespace TheAdventure;

public interface IGameEntity{
    int X { get; }
    int Y { get; }
    int Radius { get; }

    void Update(GameUpdateContext context);

    unsafe void Draw(Sdl sdl, Renderer* renderer, SpriteSheet? sprites);
}
