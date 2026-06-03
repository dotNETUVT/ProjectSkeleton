namespace TheAdventure.Game.Entities;

/// <summary>Anything that can be updated and has a position and bounding box.</summary>
public interface IEntity
{
    float X { get; }
    float Y { get; }
    int Width { get; }
    int Height { get; }
    bool IsExpired { get; }
    void Update(float deltaSeconds);
}
