namespace TheAdventure.Models;

/// <summary>
/// Common interface for objects that occupy cells on the game grid.
/// Demonstrates interface usage.
/// </summary>
public interface IGameObject
{
    /// <summary>
    /// All grid cells currently occupied by this object.
    /// </summary>
    IReadOnlyList<GridPoint> OccupiedCells { get; }
}