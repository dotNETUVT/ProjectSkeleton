using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CatGame.Components;
using CatGame.Models;

namespace CatGame;

/// <summary>Root game class — owns all state and drives the game loop.</summary>
public class CatGameMain : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private BitmapFont? _font;

    private Texture2D _white = null!;
    private Texture2D _playerTex = null!;
    private Texture2D _batSheet = null!;
    private Texture2D _projectileTex = null!;
    private Dictionary<ObstacleType, Texture2D> _obstacleSprites = new();

    private GameState _state = GameState.MainMenu;
    private float _elapsedPlayingSeconds;

    private Player _player = null!;
    private ObstacleManager _obstacleManager = null!;
    private InputHandler _inputHandler = null!;

    private readonly List<Bat> _bats = new();
    private readonly List<Projectile> _projectiles = new();
    private float _batSpawnTimer;
    private float _shootCooldown;
    private readonly Random _random = new();

    private KeyboardState _prevKeyboardState;
    private int _menuSelection;
    private int _gameOverSelection;

    public CatGameMain()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = false;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth  = GameConfig.ScreenWidth;
        _graphics.PreferredBackBufferHeight = GameConfig.ScreenHeight;
        _graphics.ApplyChanges();
        Window.Title = "Paws & Peril";
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / GameConfig.TargetFps);
        IsFixedTimeStep = true;
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch  = new SpriteBatch(GraphicsDevice);
        _inputHandler = new InputHandler();

        _white = new Texture2D(GraphicsDevice, 1, 1);
        _white.SetData(new[] { Color.White });

        var fontTex = LoadPng("Sprites/font");
        if (fontTex != null)
            _font = new BitmapFont(fontTex, charW: 16, charH: 24);

        _playerTex     = LoadPng("Sprites/cat")              ?? MakeColour(Color.Orange,     GameConfig.PlayerWidth,                              GameConfig.PlayerHeight);
        _batSheet      = LoadPng("Sprites/32x32-bat-sprite") ?? MakeColour(Color.DarkViolet, GameConfig.BatFrameSize * GameConfig.BatFrameCount,  GameConfig.BatFrameSize);
        _projectileTex = MakeColour(Color.Yellow, GameConfig.ProjectileSize, GameConfig.ProjectileSize);

        _obstacleSprites[ObstacleType.CursedYarnBall]         = LoadPng("Sprites/yarn")     ?? MakeColour(Color.Purple, GameConfig.ObstacleSize, GameConfig.ObstacleSize);
        _obstacleSprites[ObstacleType.ForbiddenSplashDroplet] = LoadPng("Sprites/droplet")  ?? MakeColour(Color.Blue,   GameConfig.ObstacleSize, GameConfig.ObstacleSize);
        _obstacleSprites[ObstacleType.AirborneCucumber]       = LoadPng("Sprites/cucumber") ?? MakeColour(Color.Green,  GameConfig.ObstacleSize, GameConfig.ObstacleSize);

        ResetComponents();
    }

    private void ResetComponents()
    {
        _player = new Player(
            (GameConfig.ScreenWidth - GameConfig.PlayerWidth) / 2f,
            GameConfig.ScreenHeight - GameConfig.PlayerHeight - 20,
            GameConfig.PlayerWidth,
            GameConfig.PlayerHeight)
        { Sprite = _playerTex };

        _obstacleManager = new ObstacleManager();
    }

    private Texture2D? LoadPng(string relativePath)
    {
        var candidates = new[]
        {
            Path.Combine("Content", relativePath + ".png"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Content", relativePath + ".png"),
        };
        foreach (var path in candidates)
        {
            if (!File.Exists(path)) continue;
            try { using var s = File.OpenRead(path); return Texture2D.FromStream(GraphicsDevice, s); }
            catch { }
        }
        return null;
    }

    private Texture2D MakeColour(Color color, int width, int height)
    {
        var tex = new Texture2D(GraphicsDevice, Math.Max(1, width), Math.Max(1, height));
        var pixels = new Color[Math.Max(1, width) * Math.Max(1, height)];
        Array.Fill(pixels, color);
        tex.SetData(pixels);
        return tex;
    }

    private void FillRect(Rectangle rect, Color color) =>
        _spriteBatch.Draw(_white, rect, color);

    private void DrawText(string text, Vector2 pos, Color color, float scale = 1f) =>
        _font?.Draw(_spriteBatch, text, pos, color, scale);

    private void DrawTextCentered(string text, float y, Color color, float scale = 1f)
    {
        if (_font == null) return;
        int w = _font.MeasureWidth(text, scale);
        _font.Draw(_spriteBatch, text, new Vector2((GameConfig.ScreenWidth - w) / 2f, y), color, scale);
    }

    private void TransitionTo(GameState newState)
    {
        if (newState == GameState.Playing)
        {
            _elapsedPlayingSeconds = 0f;
            _bats.Clear();
            _projectiles.Clear();
            _batSpawnTimer = _shootCooldown = 0f;
            _gameOverSelection = 0;
            ResetComponents();
        }

        if (newState == GameState.GameOver)
            _gameOverSelection = 0;

        _state = newState;
    }

    protected override void Update(GameTime gameTime)
    {
        var kb = Keyboard.GetState();

        switch (_state)
        {
            case GameState.MainMenu: UpdateMainMenu(kb);           break;
            case GameState.Playing:  UpdatePlaying(gameTime, kb);  break;
            case GameState.GameOver: UpdateGameOver(kb);           break;
        }

        _prevKeyboardState = kb;
        base.Update(gameTime);
    }

    private bool JustPressed(KeyboardState current, Keys key) =>
        current.IsKeyDown(key) && !_prevKeyboardState.IsKeyDown(key);

    private void UpdateMainMenu(KeyboardState kb)
    {
        if (JustPressed(kb, Keys.Up)   || JustPressed(kb, Keys.W)) _menuSelection = Math.Max(0, _menuSelection - 1);
        if (JustPressed(kb, Keys.Down) || JustPressed(kb, Keys.S)) _menuSelection = Math.Min(1, _menuSelection + 1);
        if (JustPressed(kb, Keys.Enter) || JustPressed(kb, Keys.Space))
        {
            if (_menuSelection == 0) TransitionTo(GameState.Playing);
            else Exit();
        }
    }

    private void UpdatePlaying(GameTime gameTime, KeyboardState kb)
    {
        float delta = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _elapsedPlayingSeconds += delta;

        if (_inputHandler.IsMovingLeft(kb))  _player.MoveLeft(GameConfig.PlayerStepSize, 0f);
        if (_inputHandler.IsMovingRight(kb)) _player.MoveRight(GameConfig.PlayerStepSize, GameConfig.ScreenWidth);

        _shootCooldown -= delta;
        if (_inputHandler.IsShooting(kb) && _shootCooldown <= 0f)
        {
            _shootCooldown = GameConfig.ProjectileCooldown;
            float px = _player.Position.X + GameConfig.PlayerWidth / 2f - GameConfig.ProjectileSize / 2f;
            _projectiles.Add(new Projectile(px, _player.Position.Y));
        }

        foreach (var p in _projectiles) p.Update(delta);
        _projectiles.RemoveAll(p => p.IsExpired);

        _batSpawnTimer += delta;
        if (_batSpawnTimer >= GameConfig.BatSpawnInterval)
        {
            _batSpawnTimer = 0f;
            float bx = _random.Next(0, GameConfig.ScreenWidth - GameConfig.BatWidth);
            _bats.Add(new Bat(bx));
        }

        foreach (var bat in _bats) bat.Update(delta);

        foreach (var proj in _projectiles.ToList())
        {
            foreach (var bat in _bats.ToList())
            {
                if (!bat.IsDead && proj.Bounds.Intersects(bat.Bounds))
                {
                    bat.TakeHit();
                    proj.IsExpired = true;
                    break;
                }
            }
        }
        _projectiles.RemoveAll(p => p.IsExpired);
        _bats.RemoveAll(b => b.IsDead || b.IsOffScreen);

        _obstacleManager.Update(gameTime, _elapsedPlayingSeconds);

        foreach (var bat in _bats)
        {
            if (bat.Bounds.Intersects(_player.Bounds))
            {
                TransitionTo(GameState.GameOver);
                return;
            }
        }

        foreach (var obs in _obstacleManager.ActiveObstacles)
        {
            if (_player.Bounds.Intersects(obs.Bounds))
            {
                TransitionTo(GameState.GameOver);
                return;
            }
        }
    }

    private void UpdateGameOver(KeyboardState kb)
    {
        if (JustPressed(kb, Keys.Up)   || JustPressed(kb, Keys.W)) _gameOverSelection = Math.Max(0, _gameOverSelection - 1);
        if (JustPressed(kb, Keys.Down) || JustPressed(kb, Keys.S)) _gameOverSelection = Math.Min(1, _gameOverSelection + 1);
        if (JustPressed(kb, Keys.Enter) || JustPressed(kb, Keys.Space))
        {
            if (_gameOverSelection == 0) TransitionTo(GameState.Playing);
            else TransitionTo(GameState.MainMenu);
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        switch (_state)
        {
            case GameState.MainMenu: DrawMainMenu(); break;
            case GameState.Playing:  DrawPlaying();  break;
            case GameState.GameOver: DrawGameOver(); break;
        }

        base.Draw(gameTime);
    }

    private void DrawMainMenu()
    {
        _spriteBatch.Begin();

        FillRect(new Rectangle(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight), new Color(20, 20, 40));
        _spriteBatch.Draw(_playerTex, new Rectangle(GameConfig.ScreenWidth / 2 - 32, 80, 64, 64), Color.White);
        DrawTextCentered("PAWS & PERIL", 155, Color.Yellow, 1.5f);
        DrawTextCentered("Dodge falling stuff. Shoot the bats.", 190, new Color(180, 180, 220));

        string[] labels = { "START GAME", "QUIT" };
        Color[] activeColors   = { new Color(60, 180, 60), new Color(180, 60, 60) };
        Color[] inactiveColors = { new Color(30, 80, 30),  new Color(80, 30, 30)  };

        for (int i = 0; i < labels.Length; i++)
        {
            FillRect(new Rectangle(250, 260 + i * 70, 300, 50), i == _menuSelection ? activeColors[i] : inactiveColors[i]);
            if (i == _menuSelection)
                FillRect(new Rectangle(240, 275 + i * 70, 8, 20), Color.White);
            DrawTextCentered(labels[i], 275 + i * 70, i == _menuSelection ? Color.White : new Color(180, 180, 180));
        }

        DrawTextCentered("Move: A/D   Shoot: Z   Navigate: Up/Down   Confirm: Enter", 460, new Color(120, 120, 160));
        _spriteBatch.End();
    }

    private void DrawPlaying()
    {
        _spriteBatch.Begin();

        FillRect(new Rectangle(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight), new Color(30, 30, 60));

        foreach (var bat in _bats)
            bat.Draw(_spriteBatch, _batSheet, _white);
        foreach (var proj in _projectiles)
            proj.Draw(_spriteBatch, _projectileTex);
        foreach (var obs in _obstacleManager.ActiveObstacles)
            obs.Draw(_spriteBatch, _obstacleSprites);

        _player.Draw(_spriteBatch);

        DrawText($"Time: {(int)_elapsedPlayingSeconds}s", new Vector2(10, 10), Color.White);
        DrawText($"Bats: {_bats.Count}", new Vector2(GameConfig.ScreenWidth - 120, 10), Color.White);

        if (_elapsedPlayingSeconds < 5f)
            DrawTextCentered("Move: A/D   Shoot: Z", GameConfig.ScreenHeight - 30, new Color(150, 150, 150));

        _spriteBatch.End();
    }

    private void DrawGameOver()
    {
        _spriteBatch.Begin();

        FillRect(new Rectangle(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight), new Color(40, 10, 10));
        FillRect(new Rectangle(100, 100, 600, 70), new Color(200, 60, 20));
        DrawTextCentered("GAME OVER", 115, Color.White, 1.5f);
        DrawTextCentered($"You survived {(int)_elapsedPlayingSeconds} seconds!", 190, new Color(220, 220, 100));

        string[] options = { "TRY AGAIN", "MAIN MENU" };
        for (int i = 0; i < options.Length; i++)
        {
            FillRect(new Rectangle(250, 280 + i * 70, 300, 50),
                i == _gameOverSelection ? new Color(60, 140, 200) : new Color(30, 60, 90));
            if (i == _gameOverSelection)
                FillRect(new Rectangle(240, 295 + i * 70, 8, 20), Color.White);
            DrawTextCentered(options[i], 295 + i * 70, i == _gameOverSelection ? Color.White : new Color(180, 180, 180));
        }

        _spriteBatch.End();
    }
}
