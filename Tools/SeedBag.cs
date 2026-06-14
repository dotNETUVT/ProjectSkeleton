using HarvestRush.Models;

namespace HarvestRush.Tools;

public sealed class SeedBag : ITool
{
    public string Name => "Seeds";

    public bool CanUse(Plot plot)
    {
        return plot.IsEmpty;
    }

    public int Use(Plot plot)
    {
        plot.PlaceSeed(CreateRandom());
        return 0;
    }

    private static Plant CreateRandom()
    {
        int pick = Random.Shared.Next(3);
        if (pick == 0)
        {
            return new Carrot();
        }

        if (pick == 1)
        {
            return new Tomato();
        }

        return new Pumpkin();
    }
}
