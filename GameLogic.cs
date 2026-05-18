using TheAdventure.Models;

namespace TheAdventure;

public class GameLogic
{
    private const int HeaderHeight = 60;
    private const int CellSize = 32;
    private const int Columns = 22;
    private const int Rows = 22;
    private const int InitialSnakeLength = 3;
    private const double InitialStepIntervalMs = 150.0;
    private const double MinStepIntervalMs = 80.0;
    private const string AppleAssetPath = "Assets/apple.png";

    private static readonly byte HeaderR = 0x4A, HeaderG = 0x36, HeaderB = 0x1F;
    private static readonly byte BorderR = 0xA3, BorderG = 0x5A, BorderB = 0x2E;
    private static readonly byte TileLightR = 0xF7, TileLightG = 0xB3, TileLightB = 0x3E;
    private static readonly byte TileDarkR = 0xEC, TileDarkG = 0xA1, TileDarkB = 0x2C;
    private static readonly byte FoodR = 0xE2, FoodG = 0x3D, FoodB = 0x28;
    private static readonly byte AccentR = 0xF7, AccentG = 0xB3, AccentB = 0x3E;
    private static readonly byte TrophyR = 255, TrophyG = 215, TrophyB = 0;

    private readonly GameRenderer _renderer;
    private readonly GameBoard _board;
    private readonly FoodSpawner _spawner;
    private readonly BitmapFont _font;
    private readonly int _appleTextureId;
    private readonly List<IGameEntity> _entities;

    private Snake _snake = null!;
    private Food _food = null!;
    private double _msSinceLastStep;
    private double _stepInterval;
    private int _score;
    private int _highScore;
    private GameState _state;

    public GameLogic(GameRenderer renderer, int windowWidth, int windowHeight)
    {
        _renderer = renderer;
        _font = new BitmapFont();
        _entities = new List<IGameEntity>();

        int boardPixelWidth = Columns * CellSize;
        int boardPixelHeight = Rows * CellSize;
        int offsetX = (windowWidth - boardPixelWidth) / 2;
        int offsetY = HeaderHeight + ((windowHeight - HeaderHeight - boardPixelHeight) / 2);

        _board = new GameBoard(Columns, Rows, CellSize, offsetX, offsetY);
        _spawner = new FoodSpawner(_board);

        string applePath = Path.Combine(AppContext.BaseDirectory, AppleAssetPath);
        _appleTextureId = _renderer.LoadTexture(applePath);

        Reset();
    }

    public int Score { get { return _score; } }
    public int HighScore { get { return _highScore; } }
    public GameState State { get { return _state; } }

    public void SetInitialHighScore(int value)
    {
        _highScore = value;
    }

    public void Reset()
    {
        GridPosition startPos = new GridPosition(Columns / 2, Rows / 2);
        _snake = new Snake(startPos, InitialSnakeLength, Direction.Right);

        GridPosition? foodPos = _spawner.PickEmptyCell(_snake);
        if (foodPos == null)
        {
            _food = new Food(new GridPosition(0, 0), _appleTextureId);
        }
        else
        {
            _food = new Food(foodPos.Value, _appleTextureId);
        }

        _entities.Clear();
        _entities.Add(_food);
        _entities.Add(_snake);

        _msSinceLastStep = 0;
        _stepInterval = InitialStepIntervalMs;
        _score = 0;
        _state = GameState.Playing;
    }

    public void Update(double deltaMs, Direction? requestedDirection, bool restartRequested)
    {
        if (restartRequested && _state == GameState.GameOver)
        {
            Reset();
            return;
        }

        if (_state != GameState.Playing)
        {
            return;
        }

        if (requestedDirection != null)
        {
            _snake.Steer(requestedDirection.Value);
        }

        _msSinceLastStep += deltaMs;
        while (_msSinceLastStep >= _stepInterval && _state == GameState.Playing)
        {
            _msSinceLastStep -= _stepInterval;
            StepOnce();
        }
    }

    private void StepOnce()
    {
        GridPosition nextHead = _snake.PeekNextHead();
        bool willEat = (nextHead == _food.Position);

        _snake.Step(willEat);

        if (!_board.Contains(_snake.Head))
        {
            EndGame();
            return;
        }
        if (_snake.HeadCollidesWithBody())
        {
            EndGame();
            return;
        }

        if (willEat)
        {
            _score += 10;

            GridPosition? next = _spawner.PickEmptyCell(_snake);
            if (next == null)
            {
                EndGame();
                return;
            }
            _food.Position = next.Value;

            _stepInterval = _stepInterval - 1.5;
            if (_stepInterval < MinStepIntervalMs)
            {
                _stepInterval = MinStepIntervalMs;
            }
        }
    }

    private void EndGame()
    {
        _state = GameState.GameOver;
        if (_score > _highScore)
        {
            _highScore = _score;
        }
    }

    public void Render()
    {
        _renderer.Clear(BorderR, BorderG, BorderB);
        DrawHeader();
        DrawBoard();

        foreach (IGameEntity entity in _entities)
        {
            entity.Render(_renderer, _board);
        }

        if (_state == GameState.GameOver)
        {
            DrawGameOverOverlay();
        }

        _renderer.Present();
    }

    private void DrawHeader()
    {
        int fullWidth = _board.OffsetX * 2 + _board.PixelWidth;
        _renderer.FillRect(0, 0, fullWidth, HeaderHeight, HeaderR, HeaderG, HeaderB);
        DrawScoreIndicator();
    }

    private void DrawScoreIndicator()
    {
        int iconSize = 28;
        int padding = 14;
        int numberPixelSize = 4;
        int groupGap = 40;

        int iconY = (HeaderHeight - iconSize) / 2;
        int numberY = (HeaderHeight - _font.Height(numberPixelSize)) / 2;

        int appleX = _board.OffsetX;
        _renderer.FillRect(appleX, iconY, iconSize, iconSize, FoodR, FoodG, FoodB);

        int scoreNumberX = appleX + iconSize + padding;
        _font.DrawNumber(_renderer, scoreNumberX, numberY, _score, numberPixelSize, 255, 255, 255);
        int scoreWidth = _font.MeasureNumber(_score, numberPixelSize);

        int trophyX = scoreNumberX + scoreWidth + groupGap;
        _renderer.FillRect(trophyX, iconY, iconSize, iconSize, TrophyR, TrophyG, TrophyB);

        int highScoreNumberX = trophyX + iconSize + padding;
        _font.DrawNumber(_renderer, highScoreNumberX, numberY, _highScore, numberPixelSize, 255, 255, 255);
    }

    private void DrawBoard()
    {
        for (int row = 0; row < _board.Rows; row++)
        {
            for (int col = 0; col < _board.Columns; col++)
            {
                var pixel = _board.ToPixel(new GridPosition(col, row));
                bool isLight = ((col + row) % 2 == 0);
                if (isLight)
                {
                    _renderer.FillRect(pixel.X, pixel.Y, _board.CellSize, _board.CellSize,
                        TileLightR, TileLightG, TileLightB);
                }
                else
                {
                    _renderer.FillRect(pixel.X, pixel.Y, _board.CellSize, _board.CellSize,
                        TileDarkR, TileDarkG, TileDarkB);
                }
            }
        }
    }

    private void DrawGameOverOverlay()
    {
        _renderer.FillRect(_board.OffsetX, _board.OffsetY,
            _board.PixelWidth, _board.PixelHeight,
            0, 0, 0, 160);

        int panelW = 400;
        int panelH = 280;
        int panelX = _board.OffsetX + (_board.PixelWidth - panelW) / 2;
        int panelY = _board.OffsetY + (_board.PixelHeight - panelH) / 2;
        _renderer.FillRect(panelX, panelY, panelW, panelH, HeaderR, HeaderG, HeaderB);

        _renderer.FillRect(panelX, panelY, panelW, 8, AccentR, AccentG, AccentB);

        int iconSize = 40;
        int numberPixelSize = 6;
        int gapBelowIcon = 16;

        int col1CenterX = panelX + panelW / 4;
        int col2CenterX = panelX + (panelW * 3) / 4;
        int iconsY = panelY + 40;

        _renderer.FillRect(col1CenterX - iconSize / 2, iconsY, iconSize, iconSize, FoodR, FoodG, FoodB);
        _renderer.FillRect(col2CenterX - iconSize / 2, iconsY, iconSize, iconSize, TrophyR, TrophyG, TrophyB);

        int numbersY = iconsY + iconSize + gapBelowIcon;

        int scoreWidth = _font.MeasureNumber(_score, numberPixelSize);
        _font.DrawNumber(_renderer, col1CenterX - scoreWidth / 2, numbersY, _score, numberPixelSize, 255, 255, 255);

        int highWidth = _font.MeasureNumber(_highScore, numberPixelSize);
        _font.DrawNumber(_renderer, col2CenterX - highWidth / 2, numbersY, _highScore, numberPixelSize, 255, 255, 255);

        _renderer.FillRect(panelX + 60, panelY + panelH - 30, panelW - 120, 6, AccentR, AccentG, AccentB);
    }
}