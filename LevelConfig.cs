using System.Collections.Generic;

namespace TheAdventure;

public class LevelConfig
{
    public int level { get; set; }
    public int xpRequired { get; set; }
    public List<Ability> abilities { get; set; } = null!;
}