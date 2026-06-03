namespace TheAdventure.Models;

public class GridCell
{
    public bool HasBomb { get; set; }
    public int NearbyBombs { get; set; }

    public bool IsRevealed { get; set; }
    public bool IsFlagged { get; set; }

    public bool IsExplodedBomb { get; set; }

    public bool IsCatTriggeredBomb { get; set; }
}