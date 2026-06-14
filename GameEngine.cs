using Silk.NET.SDL;

namespace TheAdventure;

public enum GameState
{
    Start,
    Playing,
    GameOver,
    Win
}

public class GameEngine
{
    private Player _player;
    private Background _background;
    private List<Asteroid> _asteroids;
    private List<OxygenPickup> _oxygens;
    private Spaceship? _spaceship;
    private Random _random;
    private double _spawnTimer;
    private double _spawnInterval = 2.5;
    private int _currentSpeed = 2;
    private int _highScore = 0;
    private const string HighScoreFile = "highscore.txt";

    public int PlayerHP => _player.HP;
    public int HighScore => _highScore;
    public GameState State { get; private set; } = GameState.Start;
    public int OxygenCollected { get; private set; } = 0;

    public int ActiveAsteroids => _asteroids.Count(a => a.IsAlive);

    public GameEngine()
    {
        _player = new Player(400, 400);
        _background = new Background();
        _asteroids = new List<Asteroid>();
        _oxygens = new List<OxygenPickup>();
        _random = new Random();
        LoadHighScore();
    }

    public void PressEnter()
    {
        if (State == GameState.Start)
        {
            State = GameState.Playing;
            for (int i = 0; i < 5; i++) SpawnOxygen();
            for (int i = 0; i < 3; i++) SpawnAsteroid();
        }
        else if (State == GameState.GameOver || State == GameState.Win)
        {
            State = GameState.Playing;
            _player = new Player(400, 400);
            _asteroids.Clear();
            _oxygens.Clear();
            _spaceship = null;
            OxygenCollected = 0;
            _spawnInterval = 2.5;
            _currentSpeed = 2;
            _spawnTimer = 0;
            for (int i = 0; i < 5; i++) SpawnOxygen();
            for (int i = 0; i < 3; i++) SpawnAsteroid();
        }
    }

    public void Update(bool up, bool down, bool left, bool right, double elapsed)
    {
        if (State != GameState.Playing) return;

        _player.Update(up, down, left, right);

        if (_player.X < 0) _player.X = 0;
        if (_player.X > 770) _player.X = 770;
        if (_player.Y < 0) _player.Y = 0;
        if (_player.Y > 770) _player.Y = 770;

        _spawnTimer += elapsed;
        if (_spawnTimer >= _spawnInterval)
        {
            _spawnTimer = 0;
            SpawnAsteroid();
        }

        for (int i = _asteroids.Count - 1; i >= 0; i--)
        {
            _asteroids[i].UpdateTowards(_player.X, _player.Y);
            if (!_asteroids[i].IsAlive)
            {
                _asteroids.RemoveAt(i);
                continue;
            }
            if (_asteroids[i].CollidesWith(_player))
            {
                _player.HP--;
                _asteroids.RemoveAt(i);

                if (_player.HP <= 0)
                {
                    State = GameState.GameOver;
                    SaveHighScore();
                    return;
                }
            }
        }

        for (int i = _oxygens.Count - 1; i >= 0; i--)
        {
            if (_oxygens[i].CollidesWith(_player))
            {
                _oxygens.RemoveAt(i);
                OxygenCollected++;
                SpawnOxygen();
                UpdateDifficulty();
            }
        }

        if (OxygenCollected >= 15 && _spaceship == null)
            _spaceship = new Spaceship(50, 50);

        if (_spaceship != null && _spaceship.CollidesWith(_player))
        {
            State = GameState.Win;
            SaveHighScore();
        }
    }

    private void UpdateDifficulty()
    {
        _spawnInterval = OxygenCollected switch
        {
            >= 15 => 1.0,
            >= 10 => 1.5,
            >= 5 => 2.0,
            _ => _spawnInterval
        };

        _currentSpeed = OxygenCollected switch
        {
            >= 15 => 5,
            >= 10 => 4,
            >= 5 => 3,
            _ => _currentSpeed
        };
    }

    private void SpawnAsteroid()
    {
        int side = _random.Next(4);
        int x, y;
        int size = _random.Next(25, 50);
        int moveType = _random.Next(10);

        (x, y) = side switch
        {
            0 => (_random.Next(800), -50),
            1 => (_random.Next(800), 850),
            2 => (-50, _random.Next(800)),
            _ => (850, _random.Next(800))
        };

        _asteroids.Add(new Asteroid(x, y, size, moveType, _currentSpeed));
    }

    private void SpawnOxygen()
    {
        int x, y;
        do
        {
            x = _random.Next(50, 750);
            y = _random.Next(50, 750);
        }
        while (_oxygens.Any(o => Math.Abs(o.X - x) < 30 && Math.Abs(o.Y - y) < 30));

        _oxygens.Add(new OxygenPickup(x, y));
    }

    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        _background.Render(sdl, renderer);

        if (State == GameState.Playing)
        {
            foreach (var oxygen in _oxygens)
                oxygen.Render(sdl, renderer);

            if (_spaceship != null)
                _spaceship.Render(sdl, renderer);

            foreach (var asteroid in _asteroids)
                asteroid.Render(sdl, renderer);

            _player.Render(sdl, renderer);

            DrawHP(sdl, renderer);
            DrawOxygen(sdl, renderer);
        }

        if (State == GameState.Start)
            DrawStart(sdl, renderer);

        if (State == GameState.GameOver)
            DrawGameOver(sdl, renderer);

        if (State == GameState.Win)
            DrawWin(sdl, renderer);
    }

    // AI-generated
    private unsafe void DrawHP(Sdl sdl, Renderer* renderer)
    {
        for (int i = 0; i < _player.HP; i++)
        {
            sdl.SetRenderDrawColor(renderer, 255, 0, 0, 255);
            for (int j = 0; j < 15; j++)
                sdl.RenderDrawLine(renderer, 20 + i * 25, 20 + j, 35 + i * 25, 20 + j);
        }
    }

    private unsafe void DrawOxygen(Sdl sdl, Renderer* renderer)
    {
        for (int i = 0; i < OxygenCollected; i++)
        {
            sdl.SetRenderDrawColor(renderer, 0, 200, 255, 255);
            for (int j = 0; j < 15; j++)
                sdl.RenderDrawLine(renderer, 20 + i * 20, 45 + j, 35 + i * 20, 45 + j);
        }
    }

    private unsafe void DrawStart(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 0, 200, 255, 255);
        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, 200, 350 + i, 600, 350 + i);

        sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        for (int i = 0; i < 5; i++)
            sdl.RenderDrawLine(renderer, 200, 400 + i, 600, 400 + i);
    }

    private unsafe void DrawGameOver(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
        for (int i = 0; i < 200; i++)
            sdl.RenderDrawLine(renderer, 150, 300 + i, 650, 300 + i);

        sdl.SetRenderDrawColor(renderer, 255, 0, 0, 255);
        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, 150, 380 + i, 650, 380 + i);

        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, 150, 420 + i, 650, 420 + i);
    }

    private unsafe void DrawWin(Sdl sdl, Renderer* renderer)
    {
        sdl.SetRenderDrawColor(renderer, 0, 0, 0, 255);
        for (int i = 0; i < 200; i++)
            sdl.RenderDrawLine(renderer, 150, 300 + i, 650, 300 + i);

        sdl.SetRenderDrawColor(renderer, 0, 255, 0, 255);
        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, 150, 380 + i, 650, 380 + i);

        for (int i = 0; i < 10; i++)
            sdl.RenderDrawLine(renderer, 150, 420 + i, 650, 420 + i);
    }
    // end AI-generated
    private void LoadHighScore()
    {
        if (File.Exists(HighScoreFile))
        {
            string content = File.ReadAllText(HighScoreFile);
            if (int.TryParse(content, out int score))
                _highScore = score;
        }
    }

    private void SaveHighScore()
    {
        if (OxygenCollected > _highScore)
        {
            _highScore = OxygenCollected;
            File.WriteAllText(HighScoreFile, _highScore.ToString());
        }
    }
}