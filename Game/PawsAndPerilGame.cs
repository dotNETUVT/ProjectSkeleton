using Silk.NET.SDL;
using TheAdventure.Game.Entities;
using TheAdventure.Game.Exceptions;
using TheAdventure.Game.Managers;
using TheAdventure.Game.Rendering;

namespace TheAdventure.Game;

public sealed class PawsAndPerilGame : IDisposable
{
    private readonly SdlRenderer _renderer;
    private readonly ScoreRepository _scores;

    private GameState _state = GameState.MainMenu;
    private Player _player = new();
    private readonly ObstacleManager _obstacles = new();
    private readonly EnemyManager _enemies = new();
    private readonly EntityManager<Projectile> _projectiles = new();

    private float _elapsed;
    private float _shootCooldown;
    private int _score;
    private int _menuSelection;
    private int _endSelection;
    private bool _disposed;

    // Input
    private bool _leftHeld, _rightHeld, _shootHeld;
    private bool _upJust, _downJust, _confirmJust;

    public PawsAndPerilGame(SdlRenderer renderer, ScoreRepository scores)
    {
        _renderer = renderer;
        _scores   = scores;
    }

    public void LoadAssets(string assetsDir)
    {
        _renderer.LoadTextureBmp("font",     Path.Combine(assetsDir, "font.bmp"));
        _renderer.LoadTextureBmp("cat",      Path.Combine(assetsDir, "cat.bmp"));
        _renderer.LoadTextureBmp("bat",      Path.Combine(assetsDir, "bat.bmp"), colorKey: true);
        _renderer.LoadTextureBmp("yarn",     Path.Combine(assetsDir, "yarn.bmp"));
        _renderer.LoadTextureBmp("droplet",  Path.Combine(assetsDir, "droplet.bmp"));
        _renderer.LoadTextureBmp("cucumber", Path.Combine(assetsDir, "cucumber.bmp"));
    }

    public void HandleKeyDown(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Left:   _leftHeld    = true;  break;
            case KeyCode.A:      _leftHeld    = true;  break;
            case KeyCode.Right:  _rightHeld   = true;  break;
            case KeyCode.D:      _rightHeld   = true;  break;
            case KeyCode.Z:      _shootHeld   = true;  break;
            case KeyCode.LCtrl:  _shootHeld   = true;  break;
            case KeyCode.Up:     _upJust      = true;  break;
            case KeyCode.W:      _upJust      = true;  break;
            case KeyCode.Down:   _downJust    = true;  break;
            case KeyCode.S:      _downJust    = true;  break;
            case KeyCode.Return: _confirmJust = true;  break;
            case KeyCode.Space:  _confirmJust = true;  break;
        }
    }

    public void HandleKeyUp(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Left:  _leftHeld  = false; break;
            case KeyCode.A:     _leftHeld  = false; break;
            case KeyCode.Right: _rightHeld = false; break;
            case KeyCode.D:     _rightHeld = false; break;
            case KeyCode.Z:     _shootHeld = false; break;
            case KeyCode.LCtrl: _shootHeld = false; break;
        }
    }

    public void Update(float deltaSeconds)
    {
        switch (_state)
        {
            case GameState.MainMenu: UpdateMenu(deltaSeconds);    break;
            case GameState.Playing:  UpdatePlaying(deltaSeconds); break;
            case GameState.GameOver:
            case GameState.Win:      UpdateEnd(deltaSeconds);     break;
        }

        _upJust = _downJust = _confirmJust = false;
    }

    private void UpdateMenu(float _)
    {
        if (_upJust)   _menuSelection = Math.Max(0, _menuSelection - 1);
        if (_downJust) _menuSelection = Math.Min(1, _menuSelection + 1);
        if (_confirmJust)
        {
            if (_menuSelection == 0) StartGame();
            else throw new GameException("Player chose to quit.");
        }
    }

    private void StartGame()
    {
        _player    = new Player();
        _elapsed   = 0f;
        _score     = 0;
        _shootCooldown = 0f;
        _obstacles.Reset();
        _enemies.Reset();
        _projectiles.Clear();
        _endSelection = 0;
        _state = GameState.Playing;
    }

    private void UpdatePlaying(float delta)
    {
        _elapsed += delta;

        if (_leftHeld)  _player.MoveLeft();
        if (_rightHeld) _player.MoveRight();

        _shootCooldown -= delta;
        if (_shootHeld && _shootCooldown <= 0f)
        {
            _shootCooldown = GameConfig.ProjectileCooldown;
            float px = _player.X + GameConfig.PlayerWidth  / 2f - GameConfig.ProjectileSize / 2f;
            _projectiles.Add(new Projectile(px, _player.Y));
        }

        _projectiles.Update(delta);
        _obstacles.Update(delta, _elapsed);
        _enemies.Update(delta, _elapsed, _player.X);

        // Projectile–bat collisions
        foreach (var proj in _projectiles.All.ToList())
        {
            foreach (var bat in _enemies.Bats.ToList())
            {
                if (!bat.IsDead && proj.Intersects(bat.X, bat.Y, bat.Width, bat.Height))
                {
                    bat.TakeHit();
                    proj.IsExpired = true;
                    if (bat.IsDead) _score += GameConfig.ScoreBatKill;
                    break;
                }
            }
            if (proj.IsExpired) continue;
            foreach (var bat in _enemies.SwiftBats.ToList())
            {
                if (!bat.IsDead && proj.Intersects(bat.X, bat.Y, bat.Width, bat.Height))
                {
                    bat.TakeHit();
                    proj.IsExpired = true;
                    if (bat.IsDead) _score += GameConfig.ScoreSwiftBatKill;
                    break;
                }
            }
        }

        // Survival score
        _score += (int)(_elapsed * GameConfig.ScorePerSecond) - (int)((_elapsed - delta) * GameConfig.ScorePerSecond);

        // Lose conditions — pattern matching on entity type
        bool playerHit = _obstacles.Active.Any(o => _player.Intersects(o.X, o.Y, o.Width, o.Height))
                      || _enemies.Bats.Any(b => !b.IsDead && _player.Intersects(b.X, b.Y, b.Width, b.Height))
                      || _enemies.SwiftBats.Any(b => !b.IsDead && _player.Intersects(b.X, b.Y, b.Width, b.Height));

        if (playerHit)
        {
            _ = _scores.SaveAsync(_score);
            _state = GameState.GameOver;
            return;
        }

        // Win condition
        if (_elapsed >= GameConfig.WinTimeSecs)
        {
            _ = _scores.SaveAsync(_score);
            _state = GameState.Win;
        }
    }

    private void UpdateEnd(float _)
    {
        if (_upJust)   _endSelection = Math.Max(0, _endSelection - 1);
        if (_downJust) _endSelection = Math.Min(1, _endSelection + 1);
        if (_confirmJust)
        {
            if (_endSelection == 0) StartGame();
            else { _menuSelection = 0; _state = GameState.MainMenu; }
        }
    }

    public void Draw()
    {
        switch (_state)
        {
            case GameState.MainMenu: DrawMenu();    break;
            case GameState.Playing:  DrawPlaying(); break;
            case GameState.GameOver: DrawEnd(false); break;
            case GameState.Win:      DrawEnd(true);  break;
        }
        _renderer.Present();
    }

    private void DrawTextCentered(string text, int y, byte r, byte g, byte b, float scale = 1f)
    {
        int w = _renderer.MeasureText(text, scale);
        _renderer.DrawText(text, (GameConfig.ScreenWidth - w) / 2, y, r, g, b, scale);
    }

    private void DrawMenu()
    {
        _renderer.Clear(20, 20, 40);

        if (_renderer.HasTexture("cat"))
            _renderer.DrawTexture("cat", GameConfig.ScreenWidth / 2 - 32, 60, 64, 64);
        else
            _renderer.FillRect(GameConfig.ScreenWidth / 2 - 32, 60, 64, 64, 255, 165, 0);

        DrawTextCentered("PAWS AND PERIL", 140, 255, 220, 0, 1.5f);
        DrawTextCentered("Dodge falling stuff. Shoot bats. Survive 60s to win!", 185, 180, 180, 220);

        string[] labels = { "START GAME", "QUIT" };
        (byte r, byte g, byte b)[] activeColors   = { (60, 180, 60), (180, 60, 60) };
        (byte r, byte g, byte b)[] inactiveColors = { (30, 80, 30),  (80, 30, 30)  };

        for (int i = 0; i < labels.Length; i++)
        {
            var (ar, ag, ab) = _menuSelection == i ? activeColors[i] : inactiveColors[i];
            _renderer.FillRect(250, 260 + i * 70, 300, 50, ar, ag, ab);
            if (_menuSelection == i)
                _renderer.FillRect(238, 275 + i * 70, 8, 20, 255, 255, 255);
            DrawTextCentered(labels[i], 275 + i * 70, 255, 255, 255);
        }

        DrawTextCentered("Move: A/D   Shoot: Z   Up/Down: navigate   Enter: confirm",
            460, 120, 120, 160);
    }

    private void DrawPlaying()
    {
        _renderer.Clear(30, 30, 60);

        // Obstacles
        foreach (var obs in _obstacles.Active)
        {
            var texName = obs.Type switch
            {
                ObstacleType.YarnBall  => "yarn",
                ObstacleType.Droplet   => "droplet",
                ObstacleType.Cucumber  => "cucumber",
                _                      => "yarn"
            };
            if (_renderer.HasTexture(texName))
                _renderer.DrawTexture(texName, (int)obs.X, (int)obs.Y, obs.Width, obs.Height);
            else
            {
                (byte r, byte g, byte b) = obs.Type switch
                {
                    ObstacleType.YarnBall  => ((byte)180, (byte)0,   (byte)180),
                    ObstacleType.Droplet   => ((byte)0,   (byte)100, (byte)255),
                    ObstacleType.Cucumber  => ((byte)0,   (byte)180, (byte)0),
                    _                      => ((byte)200, (byte)200, (byte)200)
                };
                _renderer.FillRect((int)obs.X, (int)obs.Y, obs.Width, obs.Height, r, g, b);
            }
        }

        // Regular bats
        foreach (var bat in _enemies.Bats.Where(b => !b.IsDead))
        {
            if (_renderer.HasTexture("bat"))
                _renderer.DrawTexture("bat", (int)bat.X, (int)bat.Y, bat.Width, bat.Height,
                    bat.CurrentFrame * GameConfig.BatFrameSize, 0,
                    GameConfig.BatFrameSize, GameConfig.BatFrameSize);
            else
                _renderer.FillRect((int)bat.X, (int)bat.Y, bat.Width, bat.Height, 120, 0, 200);

            int barX = (int)bat.X + (bat.Width - GameConfig.HpBarWidth) / 2;
            int barY = (int)bat.Y + bat.Height + GameConfig.HpBarOffsetY;
            _renderer.FillRect(barX, barY, GameConfig.HpBarWidth, GameConfig.HpBarHeight, 80, 0, 0);
            int filled = (int)(GameConfig.HpBarWidth * (float)bat.Hp / GameConfig.BatMaxHp);
            if (filled > 0)
            {
                (byte r, byte g, byte b) = bat.Hp switch
                {
                    >= 3 => ((byte)0,   (byte)200, (byte)0),
                    2    => ((byte)220, (byte)220, (byte)0),
                    _    => ((byte)220, (byte)0,   (byte)0)
                };
                _renderer.FillRect(barX, barY, filled, GameConfig.HpBarHeight, r, g, b);
            }
        }

        // Swift bats — smaller, drawn in orange/red tint
        foreach (var bat in _enemies.SwiftBats.Where(b => !b.IsDead))
        {
            if (_renderer.HasTexture("bat"))
                _renderer.DrawTexture("bat", (int)bat.X, (int)bat.Y, bat.Width, bat.Height,
                    bat.CurrentFrame * GameConfig.BatFrameSize, 0,
                    GameConfig.BatFrameSize, GameConfig.BatFrameSize);
            else
                _renderer.FillRect((int)bat.X, (int)bat.Y, bat.Width, bat.Height, 255, 80, 0);
        }

        // Projectiles
        foreach (var proj in _projectiles.All)
            _renderer.FillRect((int)proj.X, (int)proj.Y, proj.Width, proj.Height, 255, 255, 0);

        // Player
        if (_renderer.HasTexture("cat"))
            _renderer.DrawTexture("cat", (int)_player.X, (int)_player.Y, _player.Width, _player.Height);
        else
            _renderer.FillRect((int)_player.X, (int)_player.Y, _player.Width, _player.Height, 255, 165, 0);

        _renderer.DrawText($"Score: {_score}", 10, 10, 255, 255, 255);
        _renderer.DrawText($"Kills: {_enemies.TotalKills}", 10, 34, 200, 200, 200);

        // Survival countdown bar
        float timeLeft = Math.Max(0, GameConfig.WinTimeSecs - _elapsed);
        int barW = (int)(GameConfig.ScreenWidth * (timeLeft / GameConfig.WinTimeSecs));
        _renderer.FillRect(0, GameConfig.ScreenHeight - 6, GameConfig.ScreenWidth, 6, 40, 40, 40);
        _renderer.FillRect(0, GameConfig.ScreenHeight - 6, barW, 6, 255, 215, 0);
        _renderer.DrawText($"Survive: {(int)timeLeft}s", GameConfig.ScreenWidth / 2 - 60, GameConfig.ScreenHeight - 24, 220, 220, 100);

        if (_elapsed < 5f)
            DrawTextCentered("Move: A/D   Shoot: Z", GameConfig.ScreenHeight - 30, 150, 150, 150);
    }

    private void DrawEnd(bool win)
    {
        _renderer.Clear(win ? (byte)10 : (byte)40, 10, win ? (byte)40 : (byte)10);

        _renderer.FillRect(100, 90, 600, 70, win ? (byte)0 : (byte)200, win ? (byte)150 : (byte)60, win ? (byte)200 : (byte)20);
        DrawTextCentered(win ? "YOU WIN!" : "GAME OVER", 105, 255, 255, 255, 1.5f);

        DrawTextCentered($"Score: {_score}", 185, 220, 220, 100);
        DrawTextCentered($"High Score: {_scores.HighScore}", 215, 100, 180, 255);

        string[] options = { "TRY AGAIN", "MAIN MENU" };
        for (int i = 0; i < options.Length; i++)
        {
            var (r, g, b) = _endSelection == i ? ((byte)60, (byte)140, (byte)200) : ((byte)30, (byte)60, (byte)90);
            _renderer.FillRect(250, 280 + i * 70, 300, 50, r, g, b);
            if (_endSelection == i)
                _renderer.FillRect(238, 295 + i * 70, 8, 20, 255, 255, 255);
            DrawTextCentered(options[i], 295 + i * 70, 255, 255, 255);
        }
    }

    private void DrawButton(int x, int y, int w, int h, string label,
        bool selected, byte ar, byte ag, byte ab, byte ir, byte ig, byte ib)
    {
        if (selected)
        {
            _renderer.FillRect(x, y, w, h, ar, ag, ab);
            _renderer.FillRect(x - 12, y + h / 2 - 8, 8, 16, 255, 255, 255);
            DrawTextCentered(label, y + h / 2 - 8, 255, 255, 255);
        }
        else
        {
            _renderer.FillRect(x, y, w, h, ir, ig, ib);
            DrawTextCentered(label, y + h / 2 - 8, 180, 180, 180);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _scores.Dispose();
        _renderer.Dispose();
        _disposed = true;
    }
}
