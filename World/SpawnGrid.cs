namespace TheAdventure.World;
// end AI-generated
public sealed class SpawnGrid
{
    private readonly int _worldWidth;
    private readonly int _minY;
    private readonly int _maxY;
    private readonly int _laneCount;
    private readonly int _bandHeight;

    public int BandCount => (_maxY - _minY) / _bandHeight;

    public SpawnGrid(int worldWidth, int minY, int maxY, int laneCount, int bandHeight)
    {
        if (worldWidth <= 0)
        {
            throw new ArgumentException("World width must be positive.", nameof(worldWidth));
        }

        if (minY < 0)
        {
            throw new ArgumentException("Minimum Y must not be negative.", nameof(minY));
        }

        if (maxY <= minY)
        {
            throw new ArgumentException("Maximum Y must be greater than minimum Y.", nameof(maxY));
        }

        if (laneCount <= 0)
        {
            throw new ArgumentException("Lane count must be positive.", nameof(laneCount));
        }

        if (bandHeight <= 0)
        {
            throw new ArgumentException("Band height must be positive.", nameof(bandHeight));
        }

        _worldWidth = worldWidth;
        _minY = minY;
        _maxY = maxY;
        _laneCount = laneCount;
        _bandHeight = bandHeight;
    }

    public int GetLaneCenterX(int laneIndex)
    {
        if (laneIndex < 0 || laneIndex >= _laneCount)
        {
            throw new ArgumentOutOfRangeException(nameof(laneIndex));
        }

        var laneWidth = _worldWidth / _laneCount;
        return laneWidth * laneIndex + laneWidth / 2;
    }

    public int GetRandomYInBand(int bandIndex, Random random)
    {
        if (bandIndex < 0 || bandIndex >= BandCount)
        {
            throw new ArgumentOutOfRangeException(nameof(bandIndex));
        }

        var bandStart = _minY + bandIndex * _bandHeight;
        var bandEnd = Math.Min(bandStart + _bandHeight, _maxY);

        return random.Next(bandStart, bandEnd);
    }

    public List<int> GetRandomDistinctLanes(int count, Random random)
    {
        if (count <= 0)
        {
            throw new ArgumentException("Count must be positive.", nameof(count));
        }

        if (count > _laneCount)
        {
            throw new ArgumentException("Count cannot be greater than lane count.", nameof(count));
        }

        return Enumerable
            .Range(0, _laneCount)
            .OrderBy(_ => random.Next())
            .Take(count)
            .ToList();
    }

    public List<int> GetRandomDistinctLanesThatFit(int count, int objectWidth, Random random)
    {
        if (count <= 0)
        {
            throw new ArgumentException("Count must be positive.", nameof(count));
        }

        if (objectWidth <= 0)
        {
            throw new ArgumentException("Object width must be positive.", nameof(objectWidth));
        }

        var validLanes = Enumerable
            .Range(0, _laneCount)
            .Where(lane =>
            {
                var centerX = GetLaneCenterX(lane);
                return centerX - objectWidth / 2 >= 0 &&
                       centerX + objectWidth / 2 <= _worldWidth;
            })
            .OrderBy(_ => random.Next())
            .ToList();

        if (count > validLanes.Count)
        {
            throw new ArgumentException("Count cannot be greater than the number of lanes where the object fits.", nameof(count));
        }

        return validLanes
            .Take(count)
            .ToList();
    }
}
// end AI-generated