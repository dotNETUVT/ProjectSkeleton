using System.Diagnostics;
using Silk.NET.SDL;
using TheAdventure.Game.Entities;
using TheAdventure.Game.Input;
using TheAdventure.Game.Persistence;
using TheAdventure.Game.Rendering;
using Renderer = TheAdventure.Game.Rendering.Renderer;
using SdlException = TheAdventure.Game.Exceptions.SdlException;

namespace TheAdventure.Game;


public sealed class GameApp : IDisposable
{
    private readonly Sdl _sdl;
    private readonly Renderer _renderer;
    private readonly ScoreStore _scoreStore;

    private readonly EntityManager<Pipe> _pipes = new();
    private readonly EntityManager<Cloud> _clouds = new();
    private readonly Ground _ground;
    private readonly Bird _bird;
    private readonly Random _random = new();

    private GameState _state = GameState.Ready;
    private float _pipeSpawnTimer;
    private float _stateTime;
    private int _currentScore;
    private HighScoreData _highScore = new(0, 0, DateTimeOffset.MinValue);
    private Task? _pendingSave;
    private bool _disposed;

    public GameApp(Sdl sdl, Renderer renderer, ScoreStore scoreStore)
    {
        _sdl = sdl;
        _renderer = renderer;
        _scoreStore = scoreStore;

        _ground = new Ground(
            y: GameConfig.WindowHeight - GameConfig.GroundHeight,
            width: GameConfig.WindowWidth,
            height: GameConfig.GroundHeight,
            scrollSpeed: GameConfig.GroundScrollSpeed);

        _bird = new Bird(
            x: GameConfig.BirdStartX,
            y: GameConfig.WindowHeight / 2f,
            size: GameConfig.BirdSize);

        SeedClouds();
    }

    
    public void Run()
    {
        
        _highScore = _scoreStore.LoadAsync().GetAwaiter().GetResult();
        Console.WriteLine($"[Game] Loaded high-score: best={_highScore.BestScore}, runs={_highScore.TotalRuns}");

        var stopwatch = Stopwatch.StartNew();
        var lastTime = stopwatch.Elapsed;
        bool quitRequested = false;

        while (!quitRequested)
        {
            var now = stopwatch.Elapsed;
            float dt = MathF.Min((float)(now - lastTime).TotalSeconds, 1f / 30f);
            lastTime = now;

            var input = PollInput(out quitRequested);

            if (input.QuitPressed)
            {
                quitRequested = true;
            }

            HandleInput(input);
            Update(dt);
            Render();
        }

        
        if (_pendingSave is not null)
        {
            try
            {
                _pendingSave.GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Game] Pending save failed: {ex.Message}");
            }
        }
    }

    private void SeedClouds()
    {
        for (int i = 0; i < 4; i++)
        {
            int w = _random.Next(70, 130);
            int h = _random.Next(30, 50);
            int x = _random.Next(0, GameConfig.WindowWidth);
            int y = _random.Next(40, 220);
            float speed = 18f + (float)_random.NextDouble() * 22f;
            _clouds.Add(new Cloud(x, y, w, h, speed, GameConfig.WindowWidth));
        }
    }

    private InputSnapshot PollInput(out bool quitRequested)
    {
        quitRequested = false;
        bool flap = false;
        bool restart = false;
        bool quit = false;

        var ev = new Event();
        while (_sdl.PollEvent(ref ev) != 0)
        {
            switch ((EventType)ev.Type)
            {
                case EventType.Quit:
                    quitRequested = true;
                    quit = true;
                    break;

                case EventType.Keydown when ev.Key.Repeat == 0:
                {
                    var code = (KeyCode)ev.Key.Keysym.Scancode;
                    switch (code)
                    {
                        case KeyCode.Space:
                        case KeyCode.Up:
                        case KeyCode.W:
                            flap = true;
                            break;
                        case KeyCode.R:
                            restart = true;
                            break;
                        case KeyCode.Escape:
                            quit = true;
                            quitRequested = true;
                            break;
                    }
                    break;
                }

                case EventType.Mousebuttondown when ev.Button.Button == (byte)MouseButton.Primary:
                case EventType.Fingerdown:
                    flap = true;
                    break;
            }
        }

        return new InputSnapshot(flap, restart, quit);
    }

    private void HandleInput(InputSnapshot input)
    {
        switch (_state)
        {
            case GameState.Ready when input.FlapPressed:
                StartRun();
                _bird.Flap();
                break;

            case GameState.Playing when input.FlapPressed:
                _bird.Flap();
                break;

            case GameState.GameOver when input.FlapPressed || input.RestartPressed:
                if (_stateTime > 0.6f)
                {
                    ResetToReady();
                }
                break;
        }
    }

    private void StartRun()
    {
        _state = GameState.Playing;
        _stateTime = 0f;
        _currentScore = 0;
        _pipeSpawnTimer = 0f;
        _pipes.Clear();
        _bird.Reset(GameConfig.BirdStartX, GameConfig.WindowHeight / 2f);
        _ground.SetSpeed(GameConfig.GroundScrollSpeed);
    }

    private void ResetToReady()
    {
        _state = GameState.Ready;
        _stateTime = 0f;
        _currentScore = 0;
        _pipeSpawnTimer = 0f;
        _pipes.Clear();
        _bird.Reset(GameConfig.BirdStartX, GameConfig.WindowHeight / 2f);
        _ground.SetSpeed(GameConfig.GroundScrollSpeed);
    }

    private void Update(float dt)
    {
        _stateTime += dt;
        _clouds.UpdateAll(dt);

        switch (_state)
        {
            case GameState.Ready:
                FloatBirdIdle(dt);
                _ground.Update(dt);
                break;

            case GameState.Playing:
                _bird.Update(dt);
                _ground.Update(dt);
                UpdatePipes(dt);
                ApplyScoring();
                if (DetectCollision())
                {
                    EnterGameOver();
                }
                break;

            case GameState.GameOver:
                if (!_bird.IsBelowGround(_ground.TopY))
                {
                    _bird.ApplyGravityOnly(dt);
                    if (_bird.IsBelowGround(_ground.TopY))
                    {
                        SnapBirdToGround();
                    }
                }
                break;
        }
    }

    private void FloatBirdIdle(float dt)
    {
        float center = GameConfig.WindowHeight / 2f;
        float offset = MathF.Sin(_stateTime * 4f) * 8f;
        _bird.Reset(GameConfig.BirdStartX, center + offset);
    }

    private void UpdatePipes(float dt)
    {
        _pipes.UpdateAll(dt);

        _pipeSpawnTimer += dt;
        float spawnEvery = GameConfig.PipeSpacingPx / GameConfig.GroundScrollSpeed;
        if (_pipeSpawnTimer >= spawnEvery)
        {
            _pipeSpawnTimer -= spawnEvery;
            SpawnPipe();
        }
    }

    private void SpawnPipe()
    {
        int gapY = _random.Next(GameConfig.PipeMinTop, GameConfig.PipeMaxTop);
        _pipes.Add(new Pipe(
            x: GameConfig.WindowWidth + 10,
            gapY: gapY,
            gapHeight: GameConfig.PipeGap,
            width: GameConfig.PipeWidth,
            groundY: GameConfig.WindowHeight - GameConfig.GroundHeight,
            scrollSpeed: GameConfig.GroundScrollSpeed));
    }

    private void ApplyScoring()
    {
        
        var newlyPassed = _pipes.Items
            .Where(p => !p.Scored && p.HasPassed(_bird.Bounds.Left))
            .ToList();

        foreach (var pipe in newlyPassed)
        {
            pipe.Scored = true;
            _currentScore++;
        }
    }

    private bool DetectCollision()
    {
        if (_bird.IsAboveCeiling())
        {
            return true;
        }
        if (_bird.IsBelowGround(_ground.TopY))
        {
            return true;
        }

        var birdBox = _bird.Bounds;
        return _pipes.Items.Any(p =>
            p.TopBounds.Intersects(birdBox) || p.BottomBounds.Intersects(birdBox));
    }

    private void EnterGameOver()
    {
        _state = GameState.GameOver;
        _stateTime = 0f;
        _ground.SetSpeed(0f);
        foreach (var p in _pipes.Items)
        {
            p.SetSpeed(0f);
        }

        bool isNewBest = _currentScore > _highScore.BestScore;
        var updated = new HighScoreData(
            BestScore: isNewBest ? _currentScore : _highScore.BestScore,
            TotalRuns: _highScore.TotalRuns + 1,
            LastPlayed: DateTimeOffset.Now);
        _highScore = updated;
        _pendingSave = _scoreStore.SaveAsync(updated);
    }

    private void SnapBirdToGround()
    {
        _bird.Reset(_bird.X, _ground.TopY - _bird.Size / 2f);
        _bird.Kill();
    }

    private void Render()
    {
        _renderer.BeginFrame(RgbColor.Sky);

        _clouds.RenderAll(_renderer);
        _pipes.RenderAll(_renderer);
        _ground.Render(_renderer);
        _bird.Render(_renderer);

        RenderUi();

        _renderer.EndFrame();
    }

    // AI-generated
    private void RenderUi()
    {
        int centerX = GameConfig.WindowWidth / 2;

        switch (_state)
        {
            case GameState.Ready:
                BitmapFont.DrawCentered(_renderer, "FLAPPY BIRD", centerX, 110, 6, RgbColor.White);
                BitmapFont.DrawCentered(_renderer, "PRESS SPACE TO FLAP", centerX, 220, 3, RgbColor.White);
                BitmapFont.DrawCentered(_renderer, $"BEST: {_highScore.BestScore}", centerX, 270, 3, RgbColor.White);
                break;

            case GameState.Playing:
                BitmapFont.DrawCentered(_renderer, _currentScore.ToString(), centerX, 60, 8, RgbColor.White);
                break;

            case GameState.GameOver:
                DrawGameOverPanel();
                break;
        }
    }

    private void DrawGameOverPanel()
    {
        int centerX = GameConfig.WindowWidth / 2;
        int panelW = 360;
        int panelH = 220;
        int panelX = centerX - panelW / 2;
        int panelY = 160;

        _renderer.FillRect(panelX, panelY, panelW, panelH, new RgbColor(0, 0, 0, 140));
        _renderer.DrawRectOutline(panelX, panelY, panelW, panelH, RgbColor.White, 2);

        BitmapFont.DrawCentered(_renderer, "GAME OVER", centerX, panelY + 24, 5, RgbColor.White);

        BitmapFont.DrawCentered(_renderer, $"SCORE: {_currentScore}", centerX, panelY + 80, 3, RgbColor.White);
        BitmapFont.DrawCentered(_renderer, $"BEST:  {_highScore.BestScore}", centerX, panelY + 115, 3, RgbColor.White);
        BitmapFont.DrawCentered(_renderer, $"RUNS:  {_highScore.TotalRuns}", centerX, panelY + 150, 3, RgbColor.White);

        if (_stateTime > 0.6f)
        {
            BitmapFont.DrawCentered(_renderer, "PRESS SPACE OR R", centerX, panelY + 188, 2, RgbColor.White);
        }
    }
    //end of AI-generated
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        _renderer.Dispose();
        _sdl.Quit();
        _sdl.Dispose();
        GC.SuppressFinalize(this);
    }

    
    public static GameApp Create()
    {
        var sdl = new Sdl(new SdlContext());

        int initResult = sdl.Init(
            Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);
        if (initResult < 0)
        {
            string err = sdl.GetErrorS();
            sdl.Dispose();
            throw new SdlException("Init", err);
        }

        try
        {
            var renderer = new Renderer(sdl, "Flappy Bird - .NET 10 SDL2",
                GameConfig.WindowWidth, GameConfig.WindowHeight);

            var saveDir = Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData,
                Environment.SpecialFolderOption.Create);
            var savePath = Path.Combine(saveDir, "FlappyBirdSdl", GameConfig.HighScoreFileName);
            var scoreStore = new ScoreStore(savePath);

            return new GameApp(sdl, renderer, scoreStore);
        }
        catch
        {
            sdl.Quit();
            sdl.Dispose();
            throw;
        }
    }
}
