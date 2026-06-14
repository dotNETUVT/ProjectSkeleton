namespace HarvestRush.Models;

public sealed class Carrot : Plant
{
    public Carrot()
        : base(PlantType.Carrot, TimeSpan.FromSeconds(4), 10, "Carrot")
    {
    }
}
