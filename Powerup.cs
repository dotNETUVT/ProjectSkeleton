namespace TheAdventure;

public enum PowerupType
{
    Peek,
    Swap,
    Freeze
}

public class Powerup
{
    public PowerupType Type { get; }

    public Powerup(PowerupType type)
    {
        Type = type;
    }

    public string GetName()
    {
        return Type switch
        {
            PowerupType.Peek => "PEEK",
            PowerupType.Swap => "SWAP",
            PowerupType.Freeze => "FREEZE",
            _ => "UNKNOWN"
        };
    }

}
