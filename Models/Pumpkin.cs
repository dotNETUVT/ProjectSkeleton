namespace HarvestRush.Models;

public sealed class Pumpkin : Plant
{
    public Pumpkin()
        : base(PlantType.Pumpkin, TimeSpan.FromSeconds(15), 50, "Pumpkin")
    {
    }
}
