using HarvestRush.Models;

namespace HarvestRush.Tools;

public interface ITool
{
    string Name { 
        get; 
    }
    bool CanUse(Plot plot);
    int Use(Plot plot);
}
