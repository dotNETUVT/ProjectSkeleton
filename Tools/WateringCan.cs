using HarvestRush.Models;

namespace HarvestRush.Tools;

public sealed class WateringCan : ITool
{
    public string Name => "Water";

    public bool CanUse(Plot plot)
    {
        return plot.Plant != null && plot.Plant.State == PlantState.Seed;
    }

    public int Use(Plot plot)
    {
        if (plot.Plant != null)
        {
            plot.Plant.Water();
        }

        return 0;
    }
}
