namespace HarvestRush.Models;

public abstract class Plant
{
    private static readonly TimeSpan WiltAfter = TimeSpan.FromSeconds(8);

    private TimeSpan _growElapsed;
    private TimeSpan _matureElapsed;

    protected Plant(PlantType type, TimeSpan growTime, int value, string name)
    {
        Type = type;
        GrowTime = growTime;
        Value = value;
        Name = name;
    }

    public PlantType Type { get; }

    public TimeSpan GrowTime { get; }

    public int Value { get; }

    public string Name { get; }

    public PlantState State { get; private set; } = PlantState.Seed;

    public double GrowthFraction
    {
        get
        {
            if (State == PlantState.Seed)
            {
                return 0.0;
            }

            if (State == PlantState.Mature || State == PlantState.Wilted)
            {
                return 1.0;
            }

            return Math.Clamp(_growElapsed / GrowTime, 0.0, 1.0);
        }
    }

    public bool IsMature => State == PlantState.Mature;

    public void Water()
    {
        if (State == PlantState.Seed)
        {
            State = PlantState.Watered;
        }
    }

    public void Update(TimeSpan elapsed)
    {
        if (State == PlantState.Watered)
        {
            State = PlantState.Growing;
        }

        if (State == PlantState.Growing)
        {
            _growElapsed += elapsed;
            if (_growElapsed >= GrowTime)
            {
                State = PlantState.Mature;
                _matureElapsed = TimeSpan.Zero;
            }
        }
        else if (State == PlantState.Mature)
        {
            _matureElapsed += elapsed;
            if (_matureElapsed >= WiltAfter)
            {
                State = PlantState.Wilted;
            }
        }
    }

    public int Harvest()
    {
        if (State == PlantState.Mature)
        {
            return Value;
        }

        return 0;
    }
}
