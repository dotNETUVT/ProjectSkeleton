namespace DungeonSnake.Game;

public enum AppleType
{
    Red,
    Green,
    Gold,
}

public static class AppleTypeExtensions
{
    public static int ScoreValue(this AppleType type)
    {
        return type switch
        {
            AppleType.Red => 1,
            AppleType.Green => 3,
            AppleType.Gold => 5,
            _ => 1,
        };
    }

    public static int GrowthValue(this AppleType type)
    {
        return type is AppleType.Gold ? 2 : 1;
    }
}
