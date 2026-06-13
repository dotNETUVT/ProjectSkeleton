namespace TheAdventure;

/// <summary>What the player chose from the post-game overlay menu.</summary>
public enum GameResult
{
    None,       // game still running
    Restart,    // play again with the same profile
    Home        // go back to the registration screen
}
