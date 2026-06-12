using Silk.NET.Maths;
using Silk.NET.SDL;

namespace TheAdventure;

public enum GameState
{
    Title,
    Playing,
    Paused,
    GameOver,
}

public enum EnemyType
{
    Slug,
    Fly,
    Blob,
    Bunny
}

public sealed class Game : IDisposable
{
    public const int ArenaWidth = 384;
    public const int ArenaHeight = 384;

    //setari wave-uri
    private const float WaveDurationSeconds = 20f;
    private const float BaseSpawnInterval = 3.0f;   //fiecare wave spawneaza un inamic la 3 sec
    private const float SpawnIntervalDelta = 0.25f; // fiecare wave scade intervalul de spawn
    private const float MinSpawnInterval = 0.5f;    // limita inferioara spawn rate
    private const int   BaseEnemyCap = 6;
    private const int   MaxEnemyCap = 12;

    //warning pentru spawn inamici
    private const float SpawnTelegraphSeconds = 0.5f;
    private const int   TelegraphHalfSize = 10;

    // setari hud
    private const int HudIconSize = 24;
    private const int HudWeaponBarHeight = 3;

    //setari puncte pt scor
    private const int ScorePerKill = 10;
    private const int ScorePerWaveSurvived = 100;

    private readonly Sdl _sdl;
    private unsafe readonly Renderer* _renderer;
    private unsafe readonly Window* _window;
    private readonly Textures _textures;

    private readonly Player _player;
    private readonly Map _map;
    private readonly AudioPlayer _audio;

    private readonly List<Bullet> _bullets = new();
    private readonly List<Enemy> _enemies = new();
    private readonly List<Pickup> _pickups = new();
    private readonly List<PendingSpawn> _pendingSpawns = new();

    private readonly Random _rng = new();

    //drop rate arme
    private const float PickupDropChance = 0.15f;

    private GameState _state = GameState.Title;
    private int _wave = 1;
    private float _waveTimer;
    private float _spawnTimer;
    private int _score;

    private int _finalScore;
    private bool _newHighScoreThisRun;

    private readonly HighScoreStore _highScoreStore;

    //folosit pentru determinare stare
    private string _lastWindowTitle = "";

    private int _cursorX;
    private int _cursorY;
    private bool _leftMouseDown;

    public unsafe Game(Sdl sdl, Renderer* renderer, Window* window)
    {
        _sdl = sdl;
        _renderer = renderer;
        _window = window;
        _textures = new Textures(sdl, renderer);
        _player = new Player(ArenaWidth / 2f, ArenaHeight / 2f);
        _map = new Map(_textures, _rng);
        _cursorX = ArenaWidth / 2;
        _cursorY = ArenaHeight / 2;

        _highScoreStore = new HighScoreStore(Path.Combine(AppContext.BaseDirectory, "highscore.txt"));

        _audio = new AudioPlayer(sdl);
    }

    public void OnMouseMotion(int x, int y)
    {
        _cursorX = x;
        _cursorY = y;
    }

    public void OnLeftMouseButton(bool pressed)
    {
        _leftMouseDown = pressed;
    }

    //apelat din program.cs cand se apasa space. folosit la inceperea si reinceperea jocului
    public void OnConfirm()
    {
        switch (_state)
        {
            case GameState.Title:
            case GameState.GameOver:
                Restart();
                _state = GameState.Playing;
                break;
        }
    }

    //folosit pt pauza
    public void OnEscape()
    {
        _state = _state switch
        {
            GameState.Playing => GameState.Paused,
            GameState.Paused  => GameState.Playing,
            _                 => _state,
        };
    }

    public void Update(float dt, ReadOnlySpan<byte> keyboard)
    {
        //pause/unpause la pause si gameover
        _audio.SetMusicPaused(_state == GameState.Paused || _state == GameState.GameOver);
        _audio.Update();

        if (_state != GameState.Playing) return;

        _player.Update(dt, keyboard);

        if (_leftMouseDown)
        {
            //tryshoot returneaza intre 0 si N gloante in functie de arma
            var newBullets = _player.TryShoot(_cursorX, _cursorY);
            if (newBullets.Count > 0)
            {
                _bullets.AddRange(newBullets);
                //audio in functie de arma
                _audio.Play(_player.ActiveWeapon switch
                {
                    WeaponType.Shotgun => "shoot-shotgun",
                    WeaponType.Rifle   => "shoot-rifle",
                    _                  => "shoot-pistol",
                });
            }
        }

        // wave si spawn timers
        _waveTimer += dt;
        if (_waveTimer >= WaveDurationSeconds)
        {
            _waveTimer = 0;
            _wave++;
            _score += ScorePerWaveSurvived;
        }

        _spawnTimer += dt;
        if (_spawnTimer >= CurrentSpawnInterval() && TotalEnemyCount() < CurrentEnemyCap())
        {
            _spawnTimer = 0;
            QueueSpawn();
        }

        //spawneaza ceea ce urmeaza
        for (int i = _pendingSpawns.Count - 1; i >= 0; i--)
        {
            _pendingSpawns[i].TimeLeft -= dt;
            if (_pendingSpawns[i].TimeLeft <= 0)
            {
                var p = _pendingSpawns[i];
                _enemies.Add(CreateEnemy(p.Type, p.X, p.Y));
                _pendingSpawns.RemoveAt(i);
            }
        }

        foreach (var b in _bullets) b.Update(dt);
        foreach (var e in _enemies) e.Update(dt, _player);
        foreach (var p in _pickups) p.Update(dt);

        //logica gloante: un glont cu pierce > 0 poate trece prin inamici; gloantele dau damage o singura data fiecarui inamic
        foreach (var b in _bullets)
        {
            if (!b.IsAlive) continue;
            foreach (var e in _enemies)
            {
                if (!e.IsAlive) continue;
                if (e == b.LastHitEnemy) continue;
                if (!e.ContainsPoint(b.X, b.Y)) continue;

                e.TakeDamage(1);
                b.LastHitEnemy = e;

                if (!e.IsAlive)
                {
                    _score += ScorePerKill;
                    TryDropPickup(e.X, e.Y);
                }

                if (b.PierceRemaining > 0)
                {
                    b.PierceRemaining--;
                }
                else
                {
                    b.IsAlive = false;
                    break;
                }
            }
        }

        //logica damage inamici
        foreach (var e in _enemies)
        {
            if (!e.IsAlive) continue;
            if (e.OverlapsBox(_player.X, _player.Y, Player.HitboxHalfSize))
            {
                _player.TakeHit();
            }
        }

        //logica pickup
        foreach (var p in _pickups)
        {
            if (!p.IsAlive) continue;
            if (p.OverlapsPlayer(_player))
            {
                _player.EquipPickup(p.Type);
                p.IsAlive = false;
            }
        }

        _bullets.RemoveAll(b => !b.IsAlive);
        _enemies.RemoveAll(e => !e.IsAlive);
        _pickups.RemoveAll(p => !p.IsAlive);

        //game over check
        if (!_player.IsAlive)
        {
            _state = GameState.GameOver;
            _finalScore = _score;
            _newHighScoreThisRun = _highScoreStore.Submit(_score);
        }
    }

    //intervalul de spawn se miceste pe parcursul turei
    private float CurrentSpawnInterval()
    {
        var interval = BaseSpawnInterval - SpawnIntervalDelta * (_wave - 1);
        return interval < MinSpawnInterval ? MinSpawnInterval : interval;
    }

    // nr maxim inamici per wave
    private int CurrentEnemyCap()
    {
        var cap = BaseEnemyCap + (_wave - 1);
        return cap > MaxEnemyCap ? MaxEnemyCap : cap;
    }
    
    private int TotalEnemyCount() => _enemies.Count + _pendingSpawns.Count;

    //pune in coada un spawn de inamic
    private void QueueSpawn()
    {
        // 0 sus, 1 dreapta, 2 jos, 3 stanga
        var side = _rng.Next(4);
        float x, y;
        switch (side)
        {
            case 0: x = _rng.Next(ArenaWidth); y = 0; break;
            case 1: x = ArenaWidth;            y = _rng.Next(ArenaHeight); break;
            case 2: x = _rng.Next(ArenaWidth); y = ArenaHeight; break;
            default: x = 0;                    y = _rng.Next(ArenaHeight); break;
        }
        _pendingSpawns.Add(new PendingSpawn
        {
            X = x,
            Y = y,
            TimeLeft = SpawnTelegraphSeconds,
            Type = PickEnemyType(),
        });
    }
    
    //alegere tip inamic, in functie de wave
    private EnemyType PickEnemyType()
    {
        int rosterSize = _wave switch
        {
            >= 7 => 4,
            >= 5 => 3,
            >= 3 => 2,
            _    => 1,
        };
        return (EnemyType)_rng.Next(rosterSize);
    }

    private Enemy CreateEnemy(EnemyType type, float x, float y) => type switch
    {
        EnemyType.Slug  => new Slug(x, y, _textures.SlugFrames),
        EnemyType.Fly   => new Fly(x, y, _textures.FlyFrames, _rng),
        EnemyType.Blob  => new Blob(x, y, _textures.BlobFrames),
        EnemyType.Bunny => new Bunny(x, y, _textures.BunnyFrames),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown enemy type."),
    };

    //15% sanse sa se dropeze un pickup. 50/50 intre shotgun si rifle
    private void TryDropPickup(float x, float y)
    {
        if (_rng.NextDouble() >= PickupDropChance) return;
        var type = _rng.Next(2) == 0 ? WeaponType.Shotgun : WeaponType.Rifle;
        _pickups.Add(new Pickup(x, y, type));
    }

    //sterge tot game state si restarteaza
    private void Restart()
    {
        _bullets.Clear();
        _enemies.Clear();
        _pickups.Clear();
        _pendingSpawns.Clear();
        _wave = 1;
        _waveTimer = 0;
        _spawnTimer = 0;
        _score = 0;
        _finalScore = 0;
        _newHighScoreThisRun = false;
        _player.Reset(ArenaWidth / 2f, ArenaHeight / 2f);

        //regenereaza mapa
        _map.Generate();
    }

    //Metoda realizata 100% de GenAI
    public unsafe void Render()
    {
        _sdl.SetRenderDrawColor(_renderer, 30, 30, 40, 255);
        _sdl.RenderClear(_renderer);

        // Ground tiles render first — every other sprite is drawn on top.
        // Visible on all states (Title / Playing / Paused / GameOver) so the title
        // screen also sits on the arena.
        _map.Draw(_sdl, _renderer);

        if (_state == GameState.Title)
        {
            DrawTitleScreen();
        }
        else
        {
            // Draw order: telegraphs → pickups → enemies → bullets → player → reticle.
            // Pickups under enemies so an enemy walking over a drop doesn't get hidden.
            DrawTelegraphs();
            foreach (var p in _pickups) p.Draw(_sdl, _renderer, _textures);
            foreach (var e in _enemies) e.Draw(_sdl, _renderer);
            foreach (var b in _bullets) b.Draw(_sdl, _renderer, _textures);

            if (_state == GameState.GameOver)
            {
                _player.DrawDead(_sdl, _renderer, _textures);
            }
            else
            {
                _player.Draw(_sdl, _renderer, _textures, _cursorX, _cursorY);
            }

            // Reticle only while actively playing — gone during pause / game over.
            if (_state == GameState.Playing)
            {
                var reticleDst = new Rectangle<int>(_cursorX - 12, _cursorY - 12, 24, 24);
                _sdl.RenderCopy(_renderer, _textures.AimReticle.Handle, (Rectangle<int>*)null, &reticleDst);
            }

            DrawHud();

            // Dim overlay on pause / game over so the state change is visually obvious.
            if (_state == GameState.Paused || _state == GameState.GameOver)
            {
                DrawDimOverlay();
            }
        }

        UpdateWindowTitle();
        _sdl.RenderPresent(_renderer);
    }


    private unsafe void DrawTitleScreen()
    {
        const int spriteScale = 3;
        const int spriteSize = 24 * spriteScale;
        var dst = new Rectangle<int>(
            ArenaWidth / 2 - spriteSize / 2,
            ArenaHeight / 2 - spriteSize / 2,
            spriteSize,
            spriteSize);
        _sdl.RenderCopy(_renderer, _textures.PlayerStationary.Handle, (Rectangle<int>*)null, &dst);
    }

    // HUD: arma curenta + timer bar
    private unsafe void DrawHud()
    {
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);

        if (_player.ActiveWeapon != WeaponType.Pistol)
        {
            var icon = _player.ActiveWeapon switch
            {
                WeaponType.Shotgun => _textures.Shotgun,
                WeaponType.Rifle   => _textures.Rifle,
                _                  => _textures.Pistol,
            };

            var iconX = ArenaWidth - HudIconSize - 6;
            var iconY = 4;
            var iconDst = new Rectangle<int>(iconX, iconY, HudIconSize, HudIconSize);
            _sdl.RenderCopy(_renderer, icon.Handle, (Rectangle<int>*)null, &iconDst);

            //timer bar se miceste de la full la 0
            var fraction = _player.WeaponTimeRemaining / Player.WeaponPickupDurationSeconds;
            if (fraction < 0) fraction = 0;
            var barWidth = (int)(HudIconSize * fraction);
            var bar = new Rectangle<int>(iconX, iconY + HudIconSize + 1, barWidth, HudWeaponBarHeight);
            _sdl.SetRenderDrawColor(_renderer, 240, 220, 80, 255);
            _sdl.RenderFillRect(_renderer, &bar);
        }
    }

    //text din window title: folosit pentru informatii legate de game state
    private unsafe void UpdateWindowTitle()
    {
        var title = _state switch
        {
            GameState.Title =>
                $"Mouse CSharpShooter  -  High Score: {_highScoreStore.HighScore}  -  Press SPACE to start",

            GameState.Paused =>
                "Mouse CSharpShooter  -  PAUSED  (press Escape to resume)",

            GameState.GameOver =>
                _newHighScoreThisRun
                    ? $"Mouse CSharpShooter  -  GAME OVER  |  NEW HIGH SCORE: {_finalScore}  (press SPACE to play again)"
                    : $"Mouse CSharpShooter  -  GAME OVER  |  Score: {_finalScore}  |  High Score: {_highScoreStore.HighScore}  (press SPACE to play again)",
            //in timpul jocului
            _  =>
                $"Mouse CSharpShooter  -  Wave {_wave}  |  Score {_score}  |  Lives {_player.Lives}  |  High Score: {_highScoreStore.HighScore}",
        };

        if (title != _lastWindowTitle)
        {
            _sdl.SetWindowTitle(_window, title);
            _lastWindowTitle = title;
        }
    }

    // warning spawnare inamici, metoda realizata 100% cu ajutorul GenAI
    private unsafe void DrawTelegraphs()
    {
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
        foreach (var p in _pendingSpawns)
        {
            // Alpha pulses from 80 → 220 as the telegraph nears completion.
            var t = 1f - (p.TimeLeft / SpawnTelegraphSeconds); // 0 → 1
            var alpha = (byte)(80 + t * 140);
            _sdl.SetRenderDrawColor(_renderer, 220, 40, 40, alpha);
            var rect = new Rectangle<int>(
                (int)p.X - TelegraphHalfSize,
                (int)p.Y - TelegraphHalfSize,
                TelegraphHalfSize * 2,
                TelegraphHalfSize * 2);
            _sdl.RenderFillRect(_renderer, &rect);
        }
    }

    //intunecare la pauza si game over
    private unsafe void DrawDimOverlay()
    {
        _sdl.SetRenderDrawBlendMode(_renderer, BlendMode.Blend);
        _sdl.SetRenderDrawColor(_renderer, 0, 0, 0, 160);
        var full = new Rectangle<int>(0, 0, ArenaWidth, ArenaHeight);
        _sdl.RenderFillRect(_renderer, &full);
    }

    public void Dispose()
    {
        _audio.Dispose();
        _textures.Dispose();
    }

    private sealed class PendingSpawn
    {
        public float X;
        public float Y;
        public float TimeLeft;
        public EnemyType Type;
    }
}
