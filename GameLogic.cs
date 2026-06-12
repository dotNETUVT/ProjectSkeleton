// AI-generated
namespace TheAdventure;

public sealed class GameLogic
{
    private const int HudHeight = 110;
    private const int MaximumTileSize = 64;

    private readonly GameRenderer _renderer;
    private readonly GameWindow _window;
    private readonly HighScoreStore _highScoreStore = new("highscore.json");
    private readonly List<GameEntity> _entities = [];

    private GameMap _map = GameMap.CreateDefault();
    private PlayerObject _player = new(new GridPosition(1, 1));
    private KeyObject _key = new(new GridPosition(1, 1));
    private ScoreData _scoreData = new(0);
    private GamePhase _phase = GamePhase.Running;
    private int _score;
    private int _moves;
    private string _status = "Collect the key, then reach the exit";

    public GameLogic(GameRenderer renderer, GameWindow window)
    {
        _renderer = renderer;
        _window = window;
    }

    public GameMap Map => _map;

    public async Task InitializeAsync()
    {
        _scoreData = await _highScoreStore.LoadAsync();
        Restart();
    }
    // end AI-generated
    
    public void Restart()
    {
        _map = GameMap.CreateDefault();
        _player = new PlayerObject(_map.PlayerStart);
        _key = new KeyObject(_map.KeyPosition);
        _phase = GamePhase.Running;
        _score = 0;
        _moves = 0;
        _status = "Collect the key, then reach the exit";

        _entities.Clear();
        _entities.Add(new ExitObject(_map.ExitPosition));
        _entities.Add(_key);
        _entities.AddRange(_map.CoinPositions.Select(position => new CoinObject(position)));
        _entities.AddRange(_map.EnemyPositions.Select((position, index) =>
            new EnemyObject(position, index % 2 == 0 ? Direction.Left : Direction.Right)));

        UpdateWindowTitle();
    }

    // AI-generated
    public void ProcessFrame()
    {
    }
    // end AI-generated
    
    public void TryMovePlayer(Direction direction)
    {
        if (_phase != GamePhase.Running)
        {
            return;
        }

        var nextPosition = _player.Position.Move(direction);
        if (!_map.IsWalkable(nextPosition))
        {
            _status = "A wall blocks the way";
            UpdateWindowTitle();
            return;
        }

        ++_moves;
        if (IsEnemyAt(nextPosition))
        {
            _player.MoveTo(nextPosition);
            Lose("A guard caught you");
            return;
        }

        _player.MoveTo(nextPosition);
        ResolveTile(nextPosition);
        CollectItemsAtPlayerPosition();

        if (_phase == GamePhase.Running)
        {
            UpdateEnemies();
            if (IsEnemyAt(_player.Position))
            {
                Lose("A guard ran into you");
            }
        }

        UpdateWindowTitle();
    }
    
    // AI-generated
    public bool IsEnemyAt(GridPosition position)
    {
        return _entities.OfType<EnemyObject>().Any(enemy => enemy.IsActive && enemy.Position == position);
    }

    public void RenderFrame()
    {
        var renderContext = CreateRenderContext();
        _renderer.Clear(Rgba.Black);
        RenderHud();
        RenderMap(renderContext);

        foreach (var entity in _entities.Where(entity => entity.IsActive))
        {
            entity.Render(_renderer, renderContext);
        }

        _player.Render(_renderer, renderContext);
        RenderPhaseBanner();
        _renderer.Present();
    }
    // end AI-generated

    private void ResolveTile(GridPosition position)
    {
        switch (_map.GetTile(position))
        {
            case TileType.Trap:
                Lose("You stepped on a trap");
                break;
            case TileType.Floor when position == _map.ExitPosition && _player.HasKey:
                Win();
                break;
            case TileType.Floor when position == _map.ExitPosition:
                _status = "The exit is locked";
                break;
            case TileType.Floor:
                _status = "Keep moving";
                break;
            case TileType.Wall:
                _status = "A wall blocks the way";
                break;
        }
    }

    
    private void CollectItemsAtPlayerPosition()
    {
        var coin = _entities
            .OfType<CoinObject>()
            .FirstOrDefault(item => item.IsActive && item.Position == _player.Position);
        if (coin != null)
        {
            coin.Collect();
            _score += 10;
            _status = "Coin collected";
        }

        if (_key.IsActive && _key.Position == _player.Position)
        {
            _key.Collect();
            _player.PickUpKey();
            _score += 25;
            _status = "Key collected";
        }
    }
    

    
    private void UpdateEnemies()
    {
        foreach (var updatable in _entities.OfType<IUpdatable>().ToList())
        {
            updatable.Update(this);
        }
    }
   
    private void Win()
    {
        _phase = GamePhase.Won;
        var remainingMoveBonus = Math.Max(0, 200 - _moves);
        var remainingCoinBonus = _entities.OfType<CoinObject>().Count(coin => coin.IsActive) == 0 ? 50 : 0;
        _score += 100 + remainingMoveBonus + remainingCoinBonus;
        _status = "You escaped! Press R to restart";
        SaveHighScoreIfNeededAsync().GetAwaiter().GetResult();
        UpdateWindowTitle();
    }
    private void Lose(string reason)
    {
        _phase = GamePhase.Lost;
        _player.Kill();
        _status = $"{reason}. Press R to restart";
        SaveHighScoreIfNeededAsync().GetAwaiter().GetResult();
        UpdateWindowTitle();
    }
   
    // AI-generated
    private async Task SaveHighScoreIfNeededAsync()
    {
        if (_score <= _scoreData.HighScore)
        {
            return;
        }

        _scoreData = new ScoreData(_score);
        await _highScoreStore.SaveAsync(_scoreData);
    }
    // end AI-generated
    
    private RenderContext CreateRenderContext()
    {
        var outputSize = _renderer.OutputSize;
        var availableWidth = Math.Max(1, outputSize.Width - 160);
        var availableHeight = Math.Max(1, outputSize.Height - HudHeight - 80);
        var tileSize = Math.Min(MaximumTileSize, Math.Min(availableWidth / _map.Width, availableHeight / _map.Height));
        tileSize = Math.Max(48, tileSize);

        var mapWidth = _map.Width * tileSize;
        var mapHeight = _map.Height * tileSize;
        var offsetX = Math.Max(20, (outputSize.Width - mapWidth) / 2);
        var offsetY = HudHeight + Math.Max(20, (outputSize.Height - HudHeight - mapHeight) / 2);

        return new RenderContext(tileSize, offsetX, offsetY);
    }
    
    private void RenderMap(RenderContext renderContext)
    {
        for (var y = 0; y < _map.Height; ++y)
        {
            for (var x = 0; x < _map.Width; ++x)
            {
                var position = new GridPosition(x, y);
                var (pixelX, pixelY) = renderContext.ToPixels(position);
                var tileSize = renderContext.TileSize;

                switch (_map.GetTile(position))
                {
                    case TileType.Wall:
                        _renderer.FillRect(pixelX, pixelY, tileSize, tileSize, Rgba.Wall);
                        _renderer.DrawRect(pixelX, pixelY, tileSize, tileSize, Rgba.Hud);
                        break;
                    case TileType.Trap:
                        _renderer.FillRect(pixelX, pixelY, tileSize, tileSize, Rgba.Floor);
                        _renderer.FillRect(pixelX + tileSize / 3, pixelY + tileSize / 3, tileSize / 3, tileSize / 3, Rgba.Trap);
                        break;
                    case TileType.Floor:
                        _renderer.FillRect(pixelX, pixelY, tileSize, tileSize, Rgba.Floor);
                        _renderer.DrawRect(pixelX, pixelY, tileSize, tileSize, new Rgba(64, 74, 83, 255));
                        break;
                }
            }
        }
    }
    
    private void RenderHud()
    {
        _renderer.FillRect(24, 22, 18, 18, Rgba.Coin);
        _renderer.DrawNumber(52, 12, _score, 3, Rgba.White);

        _renderer.FillRect(210, 22, 18, 18, Rgba.ExitLocked);
        _renderer.DrawNumber(238, 12, _scoreData.HighScore, 3, Rgba.White);

        _renderer.FillRect(428, 22, 18, 18, Rgba.Key);
        _renderer.DrawNumber(456, 12, _player.HasKey ? 1 : 0, 3, Rgba.White);

        _renderer.FillRect(548, 22, 18, 18, Rgba.Hud);
        _renderer.DrawNumber(576, 12, _moves, 3, Rgba.White);
    }
    
    private void RenderPhaseBanner()
    {
        var windowSize = _renderer.OutputSize;
        var color = _phase switch
        {
            GamePhase.Running => new Rgba(0, 0, 0, 0),
            GamePhase.Won => new Rgba(34, 197, 94, 190),
            GamePhase.Lost => new Rgba(239, 68, 68, 190),
            _ => new Rgba(0, 0, 0, 0),
        };

        if (_phase != GamePhase.Running)
        {
            _renderer.FillRect(0, windowSize.Height - 72, windowSize.Width, 72, color);
            _renderer.DrawNumber(windowSize.Width / 2 - 48, windowSize.Height - 58, _score, 4, Rgba.White);
        }
    }
    
    private void UpdateWindowTitle()
    {
        _window.SetTitle(
            $"Dungeon Key Run | Score: {_score} | High score: {_scoreData.HighScore} | Moves: {_moves} | {_status}");
    }
    
}
