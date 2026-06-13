namespace TheAdventure;

public sealed class Orb
{
    public Orb(Vec pos, int value)
    {
        Pos = pos;
        Value = value;
    }

    public Vec Pos { get; }

    public int Value { get; }

    public int Size => 7;
}
