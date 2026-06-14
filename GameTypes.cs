namespace TheAdventure;

public readonly record struct Point(int X, int Y);

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public enum GameState
{
    Playing,
    GameOver,
    Won
}
