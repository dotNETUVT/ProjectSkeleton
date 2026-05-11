using System.Text.Json.Serialization;

namespace TheAdventure;

public class Ability
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    [JsonPropertyName("type")]
    public string? Type { get; set; }
    
    [JsonPropertyName("value")]
    public float Value { get; set; }
    
    [JsonPropertyName("rarity")]
    public float Rarity { get; set; } = 1.0f; 

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
}