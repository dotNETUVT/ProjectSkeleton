namespace TheAdventure;

public sealed record Opponent(string Name, decimal StartingBalance, string Flavor, string BackgroundFileBaseName);

public static class Levels
{
    
    public static readonly string OpeningStory =
        "Double Down on Destiny\n\n" +
        "You were once a promising football prodigy, but life had other plans.\n" +
        "Down on your luck and desperate for a fresh start,\n" +
        "you receive an invitation to the most exclusive card tournament.\n\n" +
        "\"Beat our three champions,\" the letter reads,\n" +
        "\"and the prize money will change your life forever.\"\n\n" +
        "You arrive at the casino, wallet in hand.\n" +
        "Three opponents stand between you and redemption.\n" +
        "Three chances to prove you still have what it takes.\n\n" +
        "Press ENTER to face your destiny...";

    public static readonly string[] StorySegments =
    [
        "ROUND 1: VICTORY\n\n" +
        "You defeat Julian \"The Ghost\" Vane and claim his $1500.\n" +
        "As you collect your winnings, he laughs—not from losing,\n" +
        "but from knowing something you don't.\n\n" +
        "\"Good luck with the next one, kid,\" he whispers.\n" +
        "\"Silas doesn't play for fun. He plays to destroy.\"\n\n" +
        "You feel the pressure mounting.\n" +
        "Only two more opponents stand between you and freedom.\n\n" +
        "Press ENTER to continue...",
        
        "ROUND 2: ASCENSION\n\n" +
        "Against all odds, you've defeated Silas \"The Grinder\" Thorne.\n" +
        "The crowd erupts. Even seasoned pros are shocked.\n\n" +
        "As Silas exits the table, he approaches you:\n" +
        "\"You're good. Better than I expected.\"\n" +
        "\"But nothing—NOTHING—prepares you for The House.\"\n" +
        "\"He doesn't just play cards. He plays with lives.\"\n\n" +
        "Your hands tremble as you stack your winnings.\n" +
        "$4000 now. One more victory away from everything.\n\n" +
        "But the final opponent waits...\n\n" +
        "Press ENTER for the final showdown...",
        
        "THE CHAMPION RISES\n\n" +
        "You beat The House.\n" +
        "The undefeated. The untouchable. The legendary.\n\n" +
        "As the casino falls silent, you realize the impossible:\n" +
        "You actually won.\n\n" +
        "Your winnings total $7500—enough to turn your life around.\n" +
        "Enough to leave the past behind.\n" +
        "Enough to believe in yourself again.\n\n" +
        "The tournament director approaches with a check.\n" +
        "\"I've never seen anything like this,\" he says.\n" +
        "\"Welcome to the hall of legends, champion.\"\n\n" +
        "You did it. You're free.\n\n" +
        "PRESS R TO RESTART OR ESC TO QUIT"
    ];

    public static readonly Opponent[] Opponents =
    [
        new("Julian \"The Ghost\" Vane", 1500m, "A charming card sharp who thinks luck is on his side.", "level-1"),
        new("Silas \"The Grinder\" Thorne", 2500m, "A seasoned pro who knows every trick in the book.", "level-2"),
        new("The House", 3500m, "The final boss. Ruthless, rich, and undefeated.", "level-3"),
    ];

    public static Opponent GetOpponent(int level)
    {
        if (level < 0 || level >= Opponents.Length)
            throw new ArgumentOutOfRangeException(nameof(level));
        return Opponents[level];
    }

    public static string Story => OpeningStory;
}
