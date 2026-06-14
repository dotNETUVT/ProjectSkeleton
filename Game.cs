namespace TheAdventure;

public sealed class Game
{
    public const int Cols = 20;
    public const int Rows = 20;

    private const int WinLength = 15;

    private const double StepInterval = 0.12;

    private Snake _snake = null!;
    private Food _food = null!;
    private double _timeSinceStep;
    private Direction? _pendingTurn;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public GameState State { get; private set; }

    public Game()
    {
        HighScore = HighScoreStore.Load();
        Reset();
    }

    public void Reset()
    {
        _snake = new Snake(new Point(Cols / 2, Rows / 2));
        _food = new Food(new Point(0, 0));
        _food.Respawn(Cols, Rows, _snake);
        Score = 0;
        State = GameState.Playing;
        _timeSinceStep = 0;
        _pendingTurn = null;
    }

    public void OnKey(KeyCode key)
    {
        switch (State)
        {
            case GameState.Playing:
                Direction? direction = DirectionFromKey(key);
                if (direction is not null)
                {
                    _pendingTurn = direction;
                }
                break;

            case GameState.GameOver:
            case GameState.Won:
                if (key is KeyCode.Return or KeyCode.R)
                {
                    Reset();
                }
                break;
        }
    }

    private static Direction? DirectionFromKey(KeyCode key) => key switch
    {
        KeyCode.Up => Direction.Up,
        KeyCode.Down => Direction.Down,
        KeyCode.Left => Direction.Left,
        KeyCode.Right => Direction.Right,
        _ => null
    };

    public void Update(double elapsedSeconds)
    {
        if (State != GameState.Playing)
        {
            return;
        }

        _timeSinceStep += elapsedSeconds;
        if (_timeSinceStep < StepInterval)
        {
            return;
        }

        _timeSinceStep = 0;
        Step();
    }

    private void Step()
    {
        if (_pendingTurn is Direction turn)
        {
            _snake.TurnTo(turn);
            _pendingTurn = null;
        }

        Point next = _snake.NextHead();

        if (next.X < 0 || next.Y < 0 || next.X >= Cols || next.Y >= Rows)
        {
            EndGame();
            return;
        }

        bool eating = next == _food.Position;

        var bodyToCheck = eating ? _snake.Body : _snake.Body.Take(_snake.Body.Count - 1);
        if (bodyToCheck.Any(part => part == next))
        {
            EndGame();
            return;
        }

        _snake.MoveTo(next, eating);

        if (eating)
        {
            Score++;
            if (_snake.Body.Count >= WinLength)
            {
                Win();
                return;
            }

            _food.Respawn(Cols, Rows, _snake);
        }
    }

    private void EndGame()
    {
        State = GameState.GameOver;
        SaveIfRecord();
        Console.WriteLine($"Game over! Score: {Score}. High score: {HighScore}. " +
                          "Press R or Enter to play again, Esc to quit.");
    }

    private void Win()
    {
        State = GameState.Won;
        SaveIfRecord();
        Console.WriteLine($"You win! Score: {Score}. High score: {HighScore}.");
    }

    private void SaveIfRecord()
    {
        if (Score <= HighScore)
        {
            return;
        }

        HighScore = Score;
        try
        {
            HighScoreStore.Save(HighScore);
        }
        catch (HighScoreException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Draw(GameRenderer renderer)
    {
        (byte r, byte g, byte b) background = State switch
        {
            GameState.GameOver => (60, 20, 20),
            GameState.Won => (20, 50, 20),
            _ => (20, 20, 30)
        };

        renderer.Clear(background.r, background.g, background.b);
        _food.Draw(renderer);
        _snake.Draw(renderer);
        renderer.Present();
    }
}
