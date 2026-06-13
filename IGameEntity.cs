namespace TheAdventure;

/// <summary>Anything that knows how to draw itself onto the SDL canvas.</summary>
public interface IRenderable
{
    void Render(SdlRenderer renderer);
}

/// <summary>Anything that requires a per-tick logical update.</summary>
public interface IUpdatable
{
    void Update(TimeSpan elapsed);
}

/// <summary>
/// Combined interface for full game entities that need both update and render passes.
/// Snake and Food implement only <see cref="IRenderable"/> because the game loop
/// controls their tick timing directly.
/// </summary>
public interface IGameEntity : IRenderable, IUpdatable { }
