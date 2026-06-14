using HarvestRush.Interfaces;
using HarvestRush.Models;
using HarvestRush.Tools;

namespace HarvestRush.Game;

/// <summary>Owns all mutable game state and the rules: movement, growth, scoring, timer and phases.</summary>
public sealed class GameState
{
    public static readonly TimeSpan RoundDuration = TimeSpan.FromSeconds(60);

    private readonly ISaveable _save;
    private readonly ITool[] _tools = { new SeedBag(), new WateringCan(), new Sickle() };

    public GameState(ISaveable save, int highScore)
    {
        _save = save;
        HighScore = highScore;

        Grid = new Plot[Layout.Rows, Layout.Cols];
        for (int row = 0; row < Layout.Rows; row++)
        {
            for (int col = 0; col < Layout.Cols; col++)
            {
                int x = Layout.OriginX + col * Layout.Tile;
                int y = Layout.OriginY + row * Layout.Tile;
                Grid[row, col] = new Plot(row, col, x, y, Layout.Tile);
            }
        }

        Player = new Player(
            minX: 8,
            minY: Layout.PlayTop + 8,
            maxX: Layout.Width - 8,
            maxY: Layout.PlayBottom - 8);

        TimeRemaining = RoundDuration;
    }

    public GamePhase Phase { get; private set; } = GamePhase.Start;

    public Plot[,] Grid { get; }

    public Player Player { get; }

    public int Score { get; private set; }

    public int HighScore { get; private set; }

    public bool NewHighScore { get; private set; }

    public TimeSpan TimeRemaining { get; private set; }

    public int SelectedToolIndex { get; private set; }

    public IReadOnlyList<ITool> Tools => _tools;

    public ITool SelectedTool => _tools[SelectedToolIndex];

    public bool QuitRequested { get; private set; }

    // Number of plants ready to harvest right now (LINQ over the grid).
    public int RipeCount => Grid.Cast<Plot>().Count(p => p.Plant != null && p.Plant.IsMature);

    public void RequestQuit()
    {
        QuitRequested = true;
    }

    public void SelectTool(int index)
    {
        if (index >= 0 && index < _tools.Length)
        {
            SelectedToolIndex = index;
        }
    }

    public void StartRound()
    {
        foreach (Plot plot in Grid)
        {
            plot.Clear();
        }

        Score = 0;
        NewHighScore = false;
        SelectedToolIndex = 0;
        TimeRemaining = RoundDuration;
        Player.CenterIn();
        Phase = GamePhase.Playing;
    }

    /// <summary>Applies the selected tool to the plot the player is standing on.</summary>
    public void Interact()
    {
        if (Phase != GamePhase.Playing)
        {
            return;
        }

        Plot? plot = PlotUnderPlayer();
        if (plot != null && SelectedTool.CanUse(plot))
        {
            Score += SelectedTool.Use(plot);
        }
    }

    public Plot? PlotUnderPlayer()
    {
        float px = Player.CenterX;
        float py = Player.CenterY;
        foreach (Plot plot in Grid)
        {
            if (plot.Contains(px, py))
            {
                return plot;
            }
        }

        return null;
    }

    public void Update(TimeSpan elapsed, ReadOnlySpan<byte> keyboard)
    {
        if (Phase != GamePhase.Playing)
        {
            return;
        }

        Player.Move(elapsed, keyboard);

        foreach (Plot plot in Grid)
        {
            if (plot.Plant != null)
            {
                plot.Plant.Update(elapsed);
            }
        }

        TimeRemaining -= elapsed;
        if (TimeRemaining <= TimeSpan.Zero)
        {
            TimeRemaining = TimeSpan.Zero;
            EndRound();
        }
    }

    private void EndRound()
    {
        Phase = GamePhase.GameOver;

        if (Score > HighScore)
        {
            HighScore = Score;
            NewHighScore = true;
            _ = _save.SaveAsync(HighScore);
        }
    }
}
