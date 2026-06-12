using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public sealed class Game : IDisposable
{
    private readonly Sdl _sdl;
    private readonly IntPtr _window;
    private readonly IntPtr _renderer;

    private GameState _state = GameState.CharacterSelect;
    private Player? _player;
    private readonly List<Obstacle> _obstacles = new();
    private int _score;
    private int _highScore;
    private float _spawnTimer;
    private float _spawnInterval = 1.5f;
    private int _selectHighlight;  // 0 = Dino, 1 = Cat

    private static readonly Random Rng = new();

    public Game(Sdl sdl, IntPtr window, IntPtr renderer)
    {
        _sdl = sdl;
        _window = window;
        _renderer = renderer;
        _highScore = HighScoreManager.Load();
        UpdateTitle();
    }

    public void ProcessEvent(Event ev)
    {
        if (ev.Type != (uint)EventType.Keydown) return;
        var key = (KeyCode)ev.Key.Keysym.Scancode;

        switch (_state)
        {
            case GameState.CharacterSelect:
                HandleSelectInput(key);
                break;
            case GameState.Playing:
                if (key is KeyCode.Space or KeyCode.Up)
                    _player?.Jump();
                break;
            case GameState.GameOver:
                if (key is KeyCode.Space or KeyCode.Return)
                    _state = GameState.CharacterSelect;
                break;
        }

        UpdateTitle();
    }

    private void HandleSelectInput(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.Left or KeyCode.Right:
                _selectHighlight = _selectHighlight == 0 ? 1 : 0;
                break;
            case KeyCode.Return or KeyCode.Space:
                StartGame(_selectHighlight == 0 ? CharacterType.Dino : CharacterType.Cat);
                break;
            case KeyCode.One:
                StartGame(CharacterType.Dino);
                break;
            case KeyCode.Two:
                StartGame(CharacterType.Cat);
                break;
        }
    }

    private void StartGame(CharacterType type)
    {
        _player = type switch
        {
            CharacterType.Cat => new CatPlayer(100),
            _ => new DinoPlayer(100)
        };
        _obstacles.Clear();
        _score = 0;
        _spawnTimer = 0f;
        _spawnInterval = 1.5f;
        _state = GameState.Playing;
    }

    public void Update(float deltaTime)
    {
        if (_state != GameState.Playing) return;

        _player!.Update(deltaTime);

        _spawnTimer += deltaTime;
        if (_spawnTimer >= _spawnInterval)
        {
            SpawnObstacle();
            _spawnTimer = 0f;
            _spawnInterval = Math.Max(0.65f, _spawnInterval - 0.015f);
        }

        foreach (var obs in _obstacles)
            obs.Update(deltaTime);

        _obstacles.RemoveAll(o => o.IsOffScreen);

        bool hit = _obstacles.Any(o => Intersects(o.Bounds, _player!.Bounds));
        if (hit)
        {
            if (_score > _highScore)
            {
                _highScore = _score;
                HighScoreManager.Save(_highScore);
            }
            _state = GameState.GameOver;
        }
        else
        {
            _score++;
        }

        UpdateTitle();
    }

    private void SpawnObstacle()
    {
        float speed = 300f + _score * 0.08f;
        int height = Rng.Next(40, 90);
        int width = Rng.Next(20, 45);
        _obstacles.Add(new Obstacle(width, height, speed));
    }

    private static bool Intersects(Rectangle<int> a, Rectangle<int> b)
    {
        const int shrink = 6;
        return a.Origin.X + shrink < b.Origin.X + b.Size.X - shrink
            && a.Origin.X + a.Size.X - shrink > b.Origin.X + shrink
            && a.Origin.Y + shrink < b.Origin.Y + b.Size.Y - shrink
            && a.Origin.Y + a.Size.Y - shrink > b.Origin.Y + shrink;
    }

    public void Render()
    {
        unsafe
        {
            var r = (Renderer*)_renderer;
            switch (_state)
            {
                case GameState.CharacterSelect:
                    RenderCharacterSelect(r);
                    break;
                case GameState.Playing:
                    RenderGame(r);
                    break;
                case GameState.GameOver:
                    RenderGameOver(r);
                    break;
            }
            _sdl.RenderPresent(r);
        }
    }

    private unsafe void RenderCharacterSelect(Renderer* r)
    {
        _sdl.SetRenderDrawColor(r, 30, 30, 50, 255);
        _sdl.RenderClear(r);

        _sdl.SetRenderDrawColor(r, 80, 60, 40, 255);
        var ground = new Rectangle<int>(0, 700, 800, 100);
        _sdl.RenderFillRect(r, ref ground);

        DrawCharacterCard(r, 150, 500, CharacterType.Dino, _selectHighlight == 0);
        DrawCharacterCard(r, 470, 500, CharacterType.Cat, _selectHighlight == 1);
    }

    private unsafe void DrawCharacterCard(Renderer* r, int cx, int baseY, CharacterType type, bool selected)
    {
        byte cardR = selected ? (byte)80 : (byte)45;
        byte cardG = selected ? (byte)80 : (byte)45;
        byte cardB = selected ? (byte)110 : (byte)65;
        _sdl.SetRenderDrawColor(r, cardR, cardG, cardB, 255);
        var card = new Rectangle<int>(cx - 90, baseY - 160, 180, 200);
        _sdl.RenderFillRect(r, ref card);

        if (selected)
        {
            _sdl.SetRenderDrawColor(r, 255, 220, 0, 255);
            _sdl.RenderDrawLine(r, cx - 90, baseY - 160, cx + 90, baseY - 160);
            _sdl.RenderDrawLine(r, cx + 90, baseY - 160, cx + 90, baseY + 40);
            _sdl.RenderDrawLine(r, cx + 90, baseY + 40, cx - 90, baseY + 40);
            _sdl.RenderDrawLine(r, cx - 90, baseY + 40, cx - 90, baseY - 160);
        }

        if (type == CharacterType.Dino)
        {
            _sdl.SetRenderDrawColor(r, 50, 200, 80, 255);
            var body = new Rectangle<int>(cx - 20, baseY - 90, 40, 60);
            _sdl.RenderFillRect(r, ref body);
            _sdl.SetRenderDrawColor(r, 80, 220, 100, 255);
            var head = new Rectangle<int>(cx - 10, baseY - 120, 30, 35);
            _sdl.RenderFillRect(r, ref head);
            _sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
            var eye = new Rectangle<int>(cx + 12, baseY - 112, 5, 5);
            _sdl.RenderFillRect(r, ref eye);
        }
        else
        {
            _sdl.SetRenderDrawColor(r, 220, 140, 60, 255);
            var body = new Rectangle<int>(cx - 25, baseY - 70, 50, 40);
            _sdl.RenderFillRect(r, ref body);
            _sdl.SetRenderDrawColor(r, 240, 160, 80, 255);
            var earL = new Rectangle<int>(cx - 22, baseY - 95, 14, 26);
            var earR = new Rectangle<int>(cx + 8, baseY - 95, 14, 26);
            _sdl.RenderFillRect(r, ref earL);
            _sdl.RenderFillRect(r, ref earR);
            _sdl.SetRenderDrawColor(r, 0, 0, 0, 255);
            var eyeL = new Rectangle<int>(cx - 14, baseY - 58, 5, 5);
            var eyeR = new Rectangle<int>(cx + 9, baseY - 58, 5, 5);
            _sdl.RenderFillRect(r, ref eyeL);
            _sdl.RenderFillRect(r, ref eyeR);
        }

        // Number indicator (1 or 2 small bars)
        _sdl.SetRenderDrawColor(r, 200, 200, 200, 255);
        var numBg = new Rectangle<int>(cx - 12, baseY + 10, 24, 20);
        _sdl.RenderFillRect(r, ref numBg);
        _sdl.SetRenderDrawColor(r, 30, 30, 30, 255);
        int num = type == CharacterType.Dino ? 1 : 2;
        var numBar = new Rectangle<int>(cx - 4, baseY + 13, num * 7, 14);
        _sdl.RenderFillRect(r, ref numBar);
    }

    private unsafe void RenderGame(Renderer* r)
    {
        _sdl.SetRenderDrawColor(r, 180, 220, 255, 255);
        _sdl.RenderClear(r);
        _sdl.SetRenderDrawColor(r, 210, 235, 255, 255);
        var skyLow = new Rectangle<int>(0, 400, 800, 300);
        _sdl.RenderFillRect(r, ref skyLow);

        _sdl.SetRenderDrawColor(r, 100, 80, 50, 255);
        var ground = new Rectangle<int>(0, 700, 800, 100);
        _sdl.RenderFillRect(r, ref ground);
        _sdl.SetRenderDrawColor(r, 60, 45, 25, 255);
        _sdl.RenderDrawLine(r, 0, 700, 800, 700);

        _player!.Render(_sdl, _renderer);

        foreach (var obs in _obstacles)
            obs.Render(_sdl, _renderer);
    }

    private unsafe void RenderGameOver(Renderer* r)
    {
        _sdl.SetRenderDrawColor(r, 20, 10, 10, 255);
        _sdl.RenderClear(r);

        _sdl.SetRenderDrawColor(r, 200, 40, 40, 255);
        for (int i = -3; i <= 3; i++)
        {
            _sdl.RenderDrawLine(r, 330 + i, 280, 470 + i, 420);
            _sdl.RenderDrawLine(r, 470 + i, 280, 330 + i, 420);
        }

        int scoreBarW = Math.Min(_score / 5, 700);
        if (scoreBarW > 0)
        {
            _sdl.SetRenderDrawColor(r, 255, 200, 0, 255);
            var scoreBar = new Rectangle<int>(50, 480, scoreBarW, 22);
            _sdl.RenderFillRect(r, ref scoreBar);
        }

        int hiBarW = Math.Min(_highScore / 5, 700);
        if (hiBarW > 0)
        {
            _sdl.SetRenderDrawColor(r, 60, 200, 60, 255);
            var hiBar = new Rectangle<int>(50, 512, hiBarW, 14);
            _sdl.RenderFillRect(r, ref hiBar);
        }

        _sdl.SetRenderDrawColor(r, 80, 80, 80, 255);
        _sdl.RenderDrawLine(r, 50, 478, 750, 478);
        _sdl.RenderDrawLine(r, 50, 502, 750, 502);
        _sdl.RenderDrawLine(r, 50, 528, 750, 528);
    }

    private void UpdateTitle()
    {
        var title = _state switch
        {
            GameState.CharacterSelect => "Dino Dash  |  Press 1: Dino   Press 2: Cat   (arrows + Enter also work)",
            GameState.Playing => $"Score: {_score}   High Score: {_highScore}   |   SPACE / UP to jump",
            GameState.GameOver => $"GAME OVER  |  Score: {_score}   Best: {_highScore}   |   SPACE to restart",
            _ => "Dino Dash"
        };
        unsafe
        {
            _sdl.SetWindowTitle((Window*)_window, title);
        }
    }

    public void Dispose() { }
}
