namespace TheAdventure;

public record Cell
{
    public bool IsMine { get; init; }
    public bool IsRevealed { get; set; }
}

public enum GameState { Playing, Won, Lost }
public enum MouseButton { Primary = 1, Secondary = 3 }
