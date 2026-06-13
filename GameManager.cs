namespace TheAdventure;

public class GameManager : IUpdatable, IDisposable
{
    private readonly GridManager _gridManager;
    private readonly List<Ant> _ants = new();

    private TimeSpan _tickAccumulator;
    private TimeSpan _spawnAccumulator;

    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan SpawnInterval = TimeSpan.FromMilliseconds(800);

    private int _antsSpawnedThisWave;
    private int _waveTarget;

    public int Lives { get; private set; } = 5;
    public int Score { get; private set; }
    public int Wave { get; private set; } = 1;
    public int HighScore { get; private set; }
    public bool IsGameOver { get; private set; }

    public IReadOnlyList<Point> AntPositions => _ants.ConvertAll(a => a.Position);

    public event Action? HudChanged;
    public event Action? GameOver;

    public GameManager(GridManager gridManager, int highScore)
    {
        _gridManager = gridManager;
        HighScore = highScore;
        _waveTarget = Wave + 2;
        _gridManager.ValidateWallPlacement = ValidateWallPlacement;
    }

    // AI GENERATED
    public void Advance(TimeSpan elapsed)
    {
        if (IsGameOver) return;

        _spawnAccumulator += elapsed;
        while (_spawnAccumulator >= SpawnInterval)
        {
            _spawnAccumulator -= SpawnInterval;
            SpawnAnt();
        }

        _tickAccumulator += elapsed;
        while (_tickAccumulator >= TickInterval)
        {
            _tickAccumulator -= TickInterval;
            Update();
        }
    }
    // END AI GENERATED

    private void SpawnAnt()
    {
        if (_antsSpawnedThisWave >= _waveTarget) return;

        var ant = new Ant(GridManager.SpawnPoint, _gridManager.Grid, GridManager.GoalPoint);
        _ants.Add(ant);
        _antsSpawnedThisWave++;
    }

    public void Update()
    {
        foreach (IUpdatable ant in _ants)
            ant.Update();

        Score += _ants.Count(a => a.IsTrapped) * 10;
        Lives -= _ants.Count(a => a.ReachedGoal);

        _ants.RemoveAll(a => a.IsTrapped || a.ReachedGoal);

        HudChanged?.Invoke();

        if (Lives <= 0)
        {
            Lives = 0;
            IsGameOver = true;
            if (Score > HighScore) HighScore = Score;
            GameOver?.Invoke();
            return;
        }

        if (_antsSpawnedThisWave >= _waveTarget && !_ants.Any())
        {
            Wave++;
            _waveTarget = Wave + 2;
            _antsSpawnedThisWave = 0;
        }
    }

    public void Reset()
    {
        _ants.Clear();
        _tickAccumulator = TimeSpan.Zero;
        _spawnAccumulator = TimeSpan.Zero;
        _antsSpawnedThisWave = 0;
        Lives = 5;
        Score = 0;
        Wave = 1;
        _waveTarget = Wave + 2;
        IsGameOver = false;
        _gridManager.Reset();
    }

    public void ValidateWallPlacement(Point p)
    {
        if (BFS.FindPath(_gridManager.Grid, GridManager.SpawnPoint, GridManager.GoalPoint) == null)
            throw new InvalidPlacementException($"Wall at ({p.R},{p.C}) seals off the goal.", p);
    }

    public void Dispose()
    {
        _ants.Clear();
        GC.SuppressFinalize(this);
    }
}
