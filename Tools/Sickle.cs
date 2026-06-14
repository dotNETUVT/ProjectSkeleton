using HarvestRush.Models;

namespace HarvestRush.Tools;

public sealed class Sickle : ITool
{
    public string Name => "Sickle";

    public bool CanUse(Plot plot)
    {
        if (plot.Plant == null)
        {
            return false;
        }

        return plot.Plant.State == PlantState.Mature || plot.Plant.State == PlantState.Wilted;
    }

    public int Use(Plot plot)
    {
        int points = 0;
        if (plot.Plant != null)
        {
            points = plot.Plant.Harvest();
        }

        plot.Clear();
        return points;
    }
}
