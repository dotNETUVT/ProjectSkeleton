using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Game : IAsyncDisposable
{
    private const int TrackLeft= 170;
    private const int TrackRight=630;
    private const float RaceDurationSeconds=60f;
    private static readonly int[] LaneCenters=[250, 400, 550];
    private readonly int _windowWidth;
    private readonly int _windowHeight;
    private readonly Random _random=new();
    private readonly HighScoreService _highScoreService =new();
    private readonly List<Entity> _entities=[];
    private PlayerCar _player;
    private GameState _state=GameState.Menu;
    private InputState _lastInput;
    private float _obstacleSpawnTimer;
    private float _boostSpawnTimer;
    private float _raceProgress;
    private bool _finalScoreSaved;
    private int _highScore;
    public Game(int windowWidth,int windowHeight)
    {
        if(LaneCenters.Length==0)
        {
            throw new GameException("At least one lane is required."); }

        _windowWidth = windowWidth;
        _windowHeight = windowHeight;
        _player=new PlayerCar(TrackLeft, TrackRight, windowHeight);
    }

    public string WindowTitle =>
        $"F1 Pit Lane Dodge | Score: {_player.Score} | High Score: {_highScore} | Lives: {_player.Lives} | Progress: {(int)(_raceProgress * 100f)}%";

    public async Task InitializeAsync()
    {
        _highScore=await _highScoreService.LoadAsync();
        ResetGame();
    }
    public void SetInputForFrame(InputState input)
    {
        _lastInput = input;}

    public void HandleInput(InputState input)
    {
        switch (_state)
        {
            case GameState.Menu when input.Start:
                ResetGame();
                _state=GameState.Playing;
                break;

            case GameState.Won or GameState.Lost when input.Restart:
                ResetGame();
                _state=GameState.Playing;
                break;
        }
    }
    public void Update(float deltaSeconds)
    {
        if (_state !=GameState.Playing){
            return;}

        _player.HandleInput(_lastInput, deltaSeconds);
        _raceProgress += deltaSeconds / RaceDurationSeconds;
        _player.AddScore((int)(deltaSeconds * 10f));

        UpdateSpawnTimers(deltaSeconds);
        UpdateEntities(deltaSeconds);
        HandleCollisions();
        RemoveInactiveEntities();

        if(_raceProgress >= 1f)
        {
            _raceProgress =1f;
            _state= GameState.Won;
            SaveFinalScoreIfNeeded();
        }
        if(_player.Lives <= 0)
        {
            _state=GameState.Lost;
            SaveFinalScoreIfNeeded();
        } }
    public unsafe void Render(Sdl sdl, Renderer* renderer)
    {
        ClearScreen(sdl, renderer);
        DrawTrack(sdl, renderer);
        DrawPlayer(sdl, renderer);
        DrawEntities(sdl, renderer);
        DrawHud(sdl, renderer);
        DrawStateOverlay(sdl, renderer);

        sdl.RenderPresent(renderer);
    }
    public async ValueTask DisposeAsync()
    {
        if (_player.Score > _highScore)
        {
            _highScore=_player.Score;
            await _highScoreService.SaveAsync(_highScore);
        }}

    private void ResetGame()
    {
        _entities.Clear();
        _player=new PlayerCar(TrackLeft, TrackRight, _windowHeight);
        _raceProgress= 0f;
        _obstacleSpawnTimer=0.6f;
        _boostSpawnTimer=3f;
        _finalScoreSaved=false;
    }

    private void UpdateSpawnTimers(float deltaSeconds)
    {
        _obstacleSpawnTimer -=deltaSeconds;
        _boostSpawnTimer -=deltaSeconds;

        if (_obstacleSpawnTimer<=0f)
        {
            SpawnObstacle();
            _obstacleSpawnTimer = MathF.Max(0.35f, 1.1f - _raceProgress * 0.6f);}

        if (_boostSpawnTimer<=0f)
        {
            SpawnBoost();
            _boostSpawnTimer=4.5f +(float)_random.NextDouble() * 2f;
        } }

    private void SpawnObstacle()
    {
        var laneCenter=LaneCenters[_random.Next(LaneCenters.Length)];
        var width=_random.Next(32, 54);
        var height= _random.Next(50, 75);
        var x =laneCenter - width / 2f;
        var speed = 230f+_raceProgress * 150f+ _random.Next(0, 60);
        _entities.Add(new Obstacle(x, -height, width, height, speed, _windowHeight));
    }

    private void SpawnBoost()
    {
        var laneCenter=LaneCenters[_random.Next(LaneCenters.Length)];
        var x=laneCenter - 15f;
        var speed= 210f + _raceProgress * 120f;
        _entities.Add(new DrsBoost(x, -30f,speed,_windowHeight));
    }

    private void UpdateEntities(float deltaSeconds)
    {
        foreach (var entity in _entities)
        {
            entity.Update(deltaSeconds);
        }}

    private void HandleCollisions()
    {
        var collisions=_entities
            .Where(entity=>entity.IsActive)
            .Where(entity=>entity.Intersects(_player))
            .ToList();
        foreach (var entity in collisions)
        {
            switch (entity)
            {
                case Obstacle obstacle:
                    _player.Hit();
                    obstacle.Deactivate();
                    break;

                case DrsBoost boost:
                    _player.AddScore(250);
                    boost.Deactivate();
                    break;
            }
        }}

    private void RemoveInactiveEntities()
    {
        _entities.RemoveAll(entity=>!entity.IsActive);
    }
    private async void SaveFinalScoreIfNeeded()
    {
        if (_finalScoreSaved)
        {
            return;
        }
        _finalScoreSaved = true;
        if (_player.Score > _highScore)
        {
            _highScore = _player.Score;
            await _highScoreService.SaveAsync(_highScore);
        }
    }
    private static unsafe void SetColor(Sdl sdl, Renderer* renderer, byte red, byte green, byte blue)
    {
        sdl.SetRenderDrawColor(renderer, red, green, blue, 255);
    }

    private static unsafe void FillRect(Sdl sdl, Renderer* renderer, int x, int y, int width, int height)
    {
        var rect = new Rectangle<int>(x, y, width, height);
        sdl.RenderFillRect(renderer, &rect);
    }

    private unsafe void ClearScreen(Sdl sdl, Renderer* renderer)
    {
        SetColor(sdl, renderer, 20, 90, 35);
        sdl.RenderClear(renderer);
    }
    private unsafe void DrawTrack(Sdl sdl, Renderer* renderer)
    {
        SetColor(sdl, renderer,40, 40, 45);
        FillRect(sdl,renderer,TrackLeft, 0, TrackRight - TrackLeft, _windowHeight);
        SetColor(sdl, renderer, 240, 240, 240);
        FillRect(sdl,renderer,TrackLeft - 8, 0, 8, _windowHeight);
        FillRect(sdl,renderer, TrackRight, 0, 8, _windowHeight);

        SetColor(sdl, renderer,220,220,220);

        for (var y=-40; y<_windowHeight; y+= 90)
        {
            FillRect(sdl, renderer, 322, y,8, 45);
            FillRect(sdl, renderer,472,y, 8, 45);
        }
        SetColor(sdl, renderer,180,0,0);
        FillRect(sdl, renderer, TrackLeft-28,0,20, _windowHeight);
        FillRect(sdl, renderer, TrackRight + 8, 0, 20, _windowHeight);
    }

    private unsafe void DrawPlayer(Sdl sdl, Renderer* renderer)
    {
        SetColor(sdl, renderer,220,30, 30);
        FillRect(sdl, renderer,(int)_player.X, (int)_player.Y, (int)_player.Width, (int)_player.Height);
        SetColor(sdl, renderer,255,255, 255);
        FillRect(sdl, renderer,(int)_player.X + 11, (int)_player.Y + 8, 14, 20);
        SetColor(sdl, renderer,10,10,10);
        FillRect(sdl, renderer,(int)_player.X -5, (int)_player.Y + 8, 6, 14);
        FillRect(sdl, renderer,(int)(_player.X+ _player.Width - 1), (int)_player.Y + 8, 6, 14);
        FillRect(sdl, renderer,(int)_player.X- 5, (int)_player.Y + 42, 6, 14);
        FillRect(sdl, renderer,(int)(_player.X+ _player.Width - 1), (int)_player.Y + 42, 6, 14);
    }

    private unsafe void DrawEntities(Sdl sdl, Renderer* renderer)
    {
        foreach (var entity in _entities)
        {
            switch (entity)
            {
                case Obstacle:
                    SetColor(sdl, renderer,30,80,220);

                    FillRect(sdl, renderer,(int)entity.X,(int)entity.Y, (int)entity.Width, (int)entity.Height);
                    SetColor(sdl, renderer, 10, 10, 10);
                    FillRect(sdl, renderer,(int)entity.X + 5,(int)entity.Y + 8, 8, 12);
                    FillRect(sdl, renderer,(int)(entity.X + entity.Width - 13), (int)entity.Y + 8, 8, 12);
                    break;

                case DrsBoost:
                    SetColor(sdl, renderer,245,220,40);
                    FillRect(sdl, renderer,(int)entity.X,(int)entity.Y,(int)entity.Width, (int)entity.Height);
                    break;
            }}}

    private unsafe void DrawHud(Sdl sdl, Renderer* renderer)
    {
        SetColor(sdl, renderer, 15,15,15);
        FillRect(sdl, renderer, 0,0,_windowWidth, 42);
        SetColor(sdl, renderer, 220,30,30);

        for (var i=0;i< _player.Lives;i++)
        {
            FillRect(sdl, renderer,18+i * 28, 12, 20, 20);
        }
        SetColor(sdl, renderer,80,80, 80);

        FillRect(sdl,renderer,180, 14, 420, 14);

        SetColor(sdl,renderer,40, 210, 80);
        FillRect(sdl, renderer,180, 14, (int)(420 * _raceProgress), 14);

        SetColor(sdl, renderer, 245, 220, 40);
        var scoreBarWidth = Math.Clamp(_player.Score / 20, 0, 160);
        FillRect(sdl, renderer, 620, 14, scoreBarWidth, 14);
    }

    private unsafe void DrawStateOverlay(Sdl sdl, Renderer* renderer)
    {
        switch (_state)
        {
            case GameState.Menu:
                SetColor(sdl, renderer, 0, 0, 0);
                FillRect(sdl, renderer, 130, 230, 540, 240);

                SetColor(sdl, renderer, 220, 30, 30);
                FillRect(sdl, renderer, 230, 290, 340, 70);

                SetColor(sdl, renderer, 245, 220, 40);
                FillRect(sdl, renderer, 270, 385, 260, 30);
                break;

            case GameState.Won:
                SetColor(sdl, renderer, 0, 80, 35);
                FillRect(sdl, renderer, 130, 260, 540, 200);

                SetColor(sdl, renderer, 245, 220, 40);
                FillRect(sdl, renderer, 230, 320, 340, 70);
                break;

            case GameState.Lost:
                SetColor(sdl, renderer, 90, 0, 0);
                FillRect(sdl, renderer, 130, 260, 540, 200);

                SetColor(sdl, renderer, 255, 255, 255);
                FillRect(sdl, renderer, 230, 320, 340, 70);
                break;

            case GameState.Playing:
                break;
        }
    }
}