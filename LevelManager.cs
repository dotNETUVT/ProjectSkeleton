using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace TheAdventure;

public class LevelManager
{
    private List<LevelConfig> _levels = null!;
    private Random _rand = new Random();
    
    public LevelManager()
    {
        LoadLevels();
    }
    
    private void LoadLevels()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XPData.json");
        if (!File.Exists(path))
        {
            _levels = new List<LevelConfig>();
            return;
        }
        
        string json = File.ReadAllText(path);
        var wrapper = JsonSerializer.Deserialize<LevelWrapper>(json);
        _levels = wrapper?.levels ?? new List<LevelConfig>();
    }
    
    public List<Ability> GetAbilitiesForLevel(int level)
    {
        var config = _levels.Find(l => l.level == level);
        if (config != null && config.abilities != null && config.abilities.Count > 0)
            return config.abilities;
        
        if (level > 20 || config == null)
            return GenerateRandomAbilities(level);
        
        return new List<Ability>();
    }
    
    private List<Ability> GenerateRandomAbilities(int level)
    {
        var possibleUpgrades = new List<Ability>
        {// AI-generated
            new Ability { Name = "Max Health +40", Type = "maxHealth", Value = 40, Rarity = 1.0f, Icon = "Health" },
            new Ability { Name = "Max Health +55", Type = "maxHealth", Value = 55, Rarity = 0.8f, Icon = "Health" },
            new Ability { Name = "Max Health +80", Type = "maxHealth", Value = 80, Rarity = 0.6f, Icon = "Health" },
            new Ability { Name = "Movement Speed +20%", Type = "speed", Value = 0.2f, Rarity = 1.0f, Icon = "Movement_speed" },
            new Ability { Name = "Movement Speed +30%", Type = "speed", Value = 0.3f, Rarity = 0.8f, Icon = "Movement_speed" },
            new Ability { Name = "Movement Speed +45%", Type = "speed", Value = 0.45f, Rarity = 0.6f, Icon = "Movement_speed" },
            new Ability { Name = "Attack Speed +30%", Type = "attackSpeed", Value = 0.3f, Rarity = 1.0f, Icon = "Attack_speed" },
            new Ability { Name = "Attack Speed +40%", Type = "attackSpeed", Value = 0.4f, Rarity = 0.8f, Icon = "Attack_speed" },
            new Ability { Name = "Attack Speed +50%", Type = "attackSpeed", Value = 0.5f, Rarity = 0.6f, Icon = "Attack_speed" },
            new Ability { Name = "Pickup Range +40%", Type = "pickupRange", Value = 0.4f, Rarity = 1.0f, Icon = "Pickup" },
            new Ability { Name = "Pickup Range +80%", Type = "pickupRange", Value = 0.8f, Rarity = 0.8f, Icon = "Pickup" },
            new Ability { Name = "Pickup Range +90%", Type = "pickupRange", Value = 0.9f, Rarity = 0.6f, Icon = "Pickup" },
            new Ability { Name = "HP Regen +5/sec", Type = "regen", Value = 1, Rarity = 0.5f, Icon = "HP_regen" },
            new Ability { Name = "HP Regen +7/sec", Type = "regen", Value = 2, Rarity = 0.7f, Icon = "HP_regen" },
            new Ability { Name = "HP Regen +9/sec", Type = "regen", Value = 3, Rarity = 0.9f, Icon = "HP_regen" },
            new Ability { Name = "Damage +30%", Type = "damage", Value = 0.3f, Rarity = 1.0f, Icon = "Damage" },
            new Ability { Name = "Damage +50%", Type = "damage", Value = 0.5f, Rarity = 0.8f, Icon = "Damage" },
            new Ability { Name = "Damage +75%", Type = "damage", Value = 0.75f, Rarity = 0.6f, Icon = "Damage" },
            new Ability { Name = "Multi-shot +3", Type = "multiShot", Value = 3, Rarity = 0.3f, Icon = "Extra_bullet" },
            new Ability { Name = "Spread Shot 15°", Type = "spreadShot", Value = 15, Rarity = 0.5f, Icon = "Spread_shoot" },
            new Ability { Name = "Spread Shot 30°", Type = "spreadShot", Value = 30, Rarity = 0.4f, Icon = "Spread_shoot" },
            new Ability { Name = "Spread Shot 45°", Type = "spreadShot", Value = 45, Rarity = 0.3f, Icon = "Spread_shoot" },
            new Ability { Name = "Piercing Shots", Type = "piercing", Value = 1, Rarity = 0.2f, Icon = "Piercing" },
            new Ability { Name = "Chain Lightning", Type = "chainLightning", Value = 1, Rarity = 0.15f, Icon = "Chain" },
            new Ability { Name = "Auto-Aim", Type = "autoAim", Value = 1, Rarity = 0.2f, Icon = "Auto_aim" }
        };// end AI-generated
        
        var shuffled = possibleUpgrades.OrderBy(x => _rand.Next()).ToList();
        var abilities = new List<Ability>();
        for (int i = 0; i < 3 && i < shuffled.Count; i++)
            abilities.Add(shuffled[i]);
        
        while (abilities.Count < 3)
            abilities.Add(new Ability { Name = "Max Health +5", Type = "maxHealth", Value = 5, Rarity = 1.0f, Icon = "Health" });
        
        return abilities;
    }
    
    private class LevelWrapper
    {
        public List<LevelConfig> levels { get; set; } = null!;
    }
}