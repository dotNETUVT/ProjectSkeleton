namespace HarvestRush.Models;

public sealed class Tomato : Plant
{
    public Tomato()
        : base(PlantType.Tomato, TimeSpan.FromSeconds(8), 25, "Tomato")
    {
    }
}
