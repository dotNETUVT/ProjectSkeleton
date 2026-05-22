using System.Collections.Generic;

namespace NeonRider;

public class BikeConfig
{
    public int FrameWidth { get; set; }
    public int FrameHeight { get; set; }
    public string FileName { get; set; } = string.Empty;
    public Dictionary<string, int> Animations { get; set; } = new();

}