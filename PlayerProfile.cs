namespace TheAdventure;

/// <summary>
/// Immutable record capturing everything the player chose on the registration screen.
/// Passed from the registration screen into the Game so Snake and Food use the right colors.
/// </summary>
public sealed record PlayerProfile(
    string SnakeName,
    (byte R, byte G, byte B) SnakeColor,
    (byte R, byte G, byte B) FoodColor
);
