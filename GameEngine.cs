using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Silk.NET.SDL;

namespace TheAdventure;

internal enum GamePhase
{
    Menu,
    Difficulty,
    Countdown,
    Playing,
    Paused,
    GameOver,
    Stats,
}

internal enum MenuOption
{
    StartMatch,
    ChangeDifficulty,
    ViewStats,
    ResetProgress,
    Quit,
}

internal enum DifficultyLevel
{
    Easy,
    Medium,
    Hard,
    Expert,
}

internal sealed class GameState
{
    public GamePhase CurrentPhase { get; set; } = GamePhase.Menu;
    public MenuOption SelectedOption { get; set; } = MenuOption.StartMatch;
    public MatchState? CurrentMatch { get; set; }
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public string StatusMessage { get; set; } = string.Empty;
    public bool IntroDisplayed { get; set; }
}

internal sealed class TennisGame
{
    private readonly Sdl _sdl;
    private readonly IntPtr _window;
    private readonly IntPtr _renderer;
    private readonly InputHandler _inputHandler = new();
    private readonly SaveManager _saveManager;
    private readonly GameState _state = new();
    private readonly GameData _gameData;
    private readonly RenderContext _draw;
    private readonly Stopwatch _stopwatch = new();
    private float _countdownSeconds;
    private bool _shouldExit;
    private string _tempMessage = string.Empty;
    private float _tempMessageTimer = 0f;
    private const float TempMessageDuration = 2.5f;

    public unsafe TennisGame(Sdl sdl, IntPtr window, IntPtr renderer)
    {
        _sdl = sdl;
        _window = window;
        _renderer = renderer;
        _draw = new RenderContext(sdl, (Renderer*)renderer);
        var savePath = Path.Combine(AppContext.BaseDirectory, "tennis_save.json");
        _saveManager = new SaveManager(new JsonFileRepository<GameData>(savePath));
        _gameData = LoadGameDataAsync().GetAwaiter().GetResult();
    }

    public async Task RunAsync()
    {
        var ev = new Event();
        _stopwatch.Start();

        if (!_state.IntroDisplayed)
        {
            PrintHeader();
            _state.IntroDisplayed = true;
        }

        while (!_shouldExit)
        {
            var elapsed = _stopwatch.Elapsed;
            _stopwatch.Restart();
            var keyboardState = GetKeyboardState();
            var input = PollInput(ref ev, keyboardState);

            if (input.Quit)
            {
                _shouldExit = true;
            }

            Update(elapsed, input);
            Render();
        }

        await SaveProgressAsync();
    }

    private ReadOnlySpan<byte> GetKeyboardState()
    {
        unsafe
        {
            var keyState = _sdl.GetKeyboardState(null);
            return new ReadOnlySpan<byte>(keyState, (int)KeyCode.Count);
        }
    }

    private GameInputState PollInput(ref Event ev, ReadOnlySpan<byte> keyboardState)
    {
        GameInputState state = new(false, false, false, false, false, false, false, false);

        while (_sdl.PollEvent(ref ev) != 0)
        {
            if (ev.Type == (uint)EventType.Quit)
            {
                state = state with { Quit = true };
            }
        }

        return _inputHandler.Process(keyboardState, ev) with { Quit = state.Quit };
    }

    private void Update(TimeSpan elapsed, GameInputState input)
    {
        switch (_state.CurrentPhase)
        {
            case GamePhase.Menu:
                UpdateMenu(input);
                break;
            case GamePhase.Difficulty:
                UpdateDifficultyMenu(input);
                break;
            case GamePhase.Countdown:
                UpdateCountdown(elapsed, input);
                break;
            case GamePhase.Playing:
                UpdateMatch(elapsed, input);
                break;
            case GamePhase.Paused:
                UpdatePaused(input);
                break;
            case GamePhase.GameOver:
                UpdateGameOver(input);
                break;
            case GamePhase.Stats:
                if (input.Select || input.Back)
                {
                    _state.CurrentPhase = GamePhase.Menu;
                }

                break;
        }

        if (_tempMessageTimer > 0f)
        {
            _tempMessageTimer = MathF.Max(0f, _tempMessageTimer - (float)elapsed.TotalSeconds);
            if (_tempMessageTimer == 0f)
            {
                _tempMessage = string.Empty;
            }
        }
    }

    private void UpdateMenu(GameInputState input)
    {
        if (input.NavigateUp)
        {
            _state.SelectedOption = _state.SelectedOption switch
            {
                MenuOption.StartMatch => MenuOption.Quit,
                MenuOption.ChangeDifficulty => MenuOption.StartMatch,
                MenuOption.ViewStats => MenuOption.ChangeDifficulty,
                MenuOption.ResetProgress => MenuOption.ViewStats,
                MenuOption.Quit => MenuOption.ResetProgress,
                _ => MenuOption.StartMatch,
            };
        }
        else if (input.NavigateDown)
        {
            _state.SelectedOption = _state.SelectedOption switch
            {
                MenuOption.StartMatch => MenuOption.ChangeDifficulty,
                MenuOption.ChangeDifficulty => MenuOption.ViewStats,
                MenuOption.ViewStats => MenuOption.ResetProgress,
                MenuOption.ResetProgress => MenuOption.Quit,
                MenuOption.Quit => MenuOption.StartMatch,
                _ => MenuOption.StartMatch,
            };
        }

        if (!input.Select)
        {
            return;
        }

        switch (_state.SelectedOption)
        {
            case MenuOption.StartMatch:
                StartMatch();
                break;
            case MenuOption.ChangeDifficulty:
                _state.CurrentPhase = GamePhase.Difficulty;
                break;
            case MenuOption.ViewStats:
                _state.CurrentPhase = GamePhase.Stats;
                break;
            case MenuOption.ResetProgress:
                ResetProgress();
                break;
            case MenuOption.Quit:
                _shouldExit = true;
                break;
        }
    }

    private void StartMatch()
    {
        _state.CurrentMatch = new MatchState(_state.Difficulty);
        _state.CurrentPhase = GamePhase.Countdown;
        _countdownSeconds = 3.0f;
        _state.StatusMessage = "Get ready to rally.";
    }

    private void ResetProgress()
    {
        _gameData.MatchHistory.Clear();
        _gameData.PersonalBest = 0;
        _gameData.TotalRallies = 0;
        ShowTempMessage("Progress reset.");
    }

    private void UpdateMatch(TimeSpan elapsed, GameInputState input)
    {
        if (input.Back)
        {
            _state.CurrentPhase = GamePhase.Paused;
            _state.StatusMessage = "Paused.";       
         return;
        }

        var match = _state.CurrentMatch ?? throw new InvalidOperationException("Match state is missing.");
        match.Update(elapsed, input);
        _state.StatusMessage = match.IsComplete
            ? GetMatchResultMessage(match)
            : string.Empty;

        if (match.IsComplete)
        {
            RecordMatch(match);
            _state.CurrentPhase = GamePhase.GameOver;
        }
    }

    private void UpdateDifficultyMenu(GameInputState input)
    {
        if (input.NavigateUp)
        {
            _state.Difficulty = _state.Difficulty switch
            {
                DifficultyLevel.Easy => DifficultyLevel.Expert,
                DifficultyLevel.Medium => DifficultyLevel.Easy,
                DifficultyLevel.Hard => DifficultyLevel.Medium,
                DifficultyLevel.Expert => DifficultyLevel.Hard,
                _ => DifficultyLevel.Medium,
            };
        }
        else if (input.NavigateDown)
        {
            _state.Difficulty = _state.Difficulty switch
            {
                DifficultyLevel.Easy => DifficultyLevel.Medium,
                DifficultyLevel.Medium => DifficultyLevel.Hard,
                DifficultyLevel.Hard => DifficultyLevel.Expert,
                DifficultyLevel.Expert => DifficultyLevel.Easy,
                _ => DifficultyLevel.Medium,
            };
        }

        if (input.Back)
        {
            _state.CurrentPhase = GamePhase.Menu;
            return;
        }

        if (input.Select)
        {
            _state.CurrentPhase = GamePhase.Menu;
            ShowTempMessage($"Difficulty set to {_state.Difficulty}.");
        }
    }

    private void UpdateCountdown(TimeSpan elapsed, GameInputState input)
    {
        if (input.Back)
        {
            _state.CurrentPhase = GamePhase.Menu;
            ShowTempMessage("Match canceled.");
            return;
        }

        _countdownSeconds -= (float)elapsed.TotalSeconds;
        if (_countdownSeconds <= 0f)
        {
            _state.CurrentPhase = GamePhase.Playing;
            _state.StatusMessage = "First to 7 points wins.";
        }
    }

    private void ShowTempMessage(string message)
    {
        _tempMessage = message ?? string.Empty;
        _tempMessageTimer = TempMessageDuration;
    }

    private void UpdatePaused(GameInputState input)
    {
        if (input.Select)
        {
            _state.CurrentPhase = GamePhase.Playing;
            _state.StatusMessage = "Back in the rally.";
            return;
        }

        if (input.Restart)
        {
            StartMatch();
            return;
        }

        if (input.Back)
        {
            _state.CurrentPhase = GamePhase.Menu;
            _state.StatusMessage = string.Empty;
        }
    }

    private void UpdateGameOver(GameInputState input)
    {
        if (input.Restart)
        {
            StartMatch();
            return;
        }

        if (input.Select || input.Back)
        {
            _state.CurrentPhase = GamePhase.Menu;
            _state.StatusMessage = string.Empty;
        }
    }

    private static string GetMatchResultMessage(MatchState match)
    {
        return match.State switch
        {
            MatchResult.PlayerWin => "Victory! ",
            MatchResult.OpponentWin => "Defeat.",
            _ => "Match complete.",
        };
    }

    private void RecordMatch(MatchState match)
    {
        var record = new MatchRecord(
            DateTime.UtcNow,
            match.State == MatchResult.PlayerWin,
            match.Player.Score,
            match.Opponent.Score,
            match.RallyCount,
            match.Elapsed.TotalSeconds);

        _gameData.RecordMatch(record);
        SaveProgressAsync().GetAwaiter().GetResult();
    }

    private void Render()
    {
        _draw.Clear(18, 100, 29);

        switch (_state.CurrentPhase)
        {
            case GamePhase.Menu:
                DrawMenu();
                break;
            case GamePhase.Difficulty:
                DrawDifficultyMenu();
                break;
            case GamePhase.Countdown:
                DrawMatch();
                DrawCountdownOverlay();
                break;
            case GamePhase.Playing:
                DrawMatch();
                break;
            case GamePhase.Paused:
                DrawMatch();
                DrawPauseOverlay();
                break;
            case GamePhase.GameOver:
                DrawMatch();
                DrawOverlay(_state.StatusMessage);
                break;
            case GamePhase.Stats:
                DrawStats();
                break;
        }

        if (!string.IsNullOrEmpty(_tempMessage))
        {
            _draw.DrawTextCentered(_tempMessage, 0, MatchState.CourtHeight - 54, MatchState.CourtWidth, 18, 1, 255, 240, 140);
        }

        _draw.Present();
        var title = CreateWindowTitle();
        unsafe
        {
            _sdl.SetWindowTitle((Window*)_window, title);
        }
    }

    private void DrawMenu()
    {
        _draw.DrawFilledRect(40, 40, 720, 720, 10, 75, 35);
        _draw.DrawTextCentered("TENNIS RALLY", 40, 100, 720, 28, 2, 255, 255, 255);
        _draw.DrawTextCentered("CHALLENGE", 40, 160, 720, 20, 1, 220, 220, 220);
        _draw.DrawTextCentered($"Difficulty: {_state.Difficulty}", 40, 210, 720, 18, 1, 200, 200, 180);

        var items = new[]
        {
            (MenuOption.StartMatch, "Start Match"),
            (MenuOption.ChangeDifficulty, "Difficulty"),
            (MenuOption.ViewStats, "View Stats"),
            (MenuOption.ResetProgress, "Reset"),
            (MenuOption.Quit, "Quit")
        };

        for (var index = 0; index < items.Length; index++)
        {
            var (option, label) = items[index];
            var y = 300 + index * 78;
            var selected = _state.SelectedOption == option;
            var background = selected ? (240, 220, 110) : (100, 140, 80);
            var foreground = selected ? (24, 24, 24) : (240, 240, 240);
            _draw.DrawFilledRect(240, y, 320, 56, background.Item1, background.Item2, background.Item3);
            _draw.DrawTextCentered(label, 240, y, 320, 56, 1, (byte)foreground.Item1, (byte)foreground.Item2, (byte)foreground.Item3);
        }

        if (_tempMessageTimer <= 0f)
        {
            _draw.DrawTextCentered("Use W/S or Up/Down to choose,", 0, 700, 800, 6, 1, 230, 230, 230);
            _draw.DrawTextCentered("Enter to confirm.", 0, 730, 800, 6, 1, 230, 230, 230);
            _draw.DrawTextCentered(_state.StatusMessage, 0, 720, 800, 14, 1, 220, 220, 220);
        }
    }

    private void DrawDifficultyMenu()
    {
        _draw.DrawFilledRect(40, 40, 720, 720, 15, 95, 45);
        _draw.DrawTextCentered("Difficulty Selection", 40, 100, 720, 24, 1, 255, 255, 255);
        _draw.DrawTextCentered("Choose a challenge level.", 0, 180, 800, 12, 1, 220, 220, 220);

        var difficulties = new[]
        {
            DifficultyLevel.Easy,
            DifficultyLevel.Medium,
            DifficultyLevel.Hard,
            DifficultyLevel.Expert,
        };

        for (var index = 0; index < difficulties.Length; index++)
        {
            var difficulty = difficulties[index];
            var y = 300 + index * 78;
            var selected = _state.Difficulty == difficulty;
            var background = selected ? (210, 190, 90) : (90, 120, 70);
            var foreground = selected ? (24, 24, 24) : (240, 240, 240);
            _draw.DrawFilledRect(240, y, 320, 56, background.Item1, background.Item2, background.Item3);
            _draw.DrawTextCentered(difficulty.ToString(), 240, y, 320, 56, 1, (byte)foreground.Item1, (byte)foreground.Item2, (byte)foreground.Item3);
        }

        if (_tempMessageTimer <= 0f)
        {
            _draw.DrawTextCentered("Press Enter to confirm,", 0, 660, 800, 6, 1, 230, 230, 230);
            _draw.DrawTextCentered("Esc to return.", 0, 690, 800, 6, 1, 230, 230, 230);
        }
    
    }

    private void DrawMatch()
    {
        _draw.DrawCourt();
        var match = _state.CurrentMatch ?? throw new InvalidOperationException("Match state is missing.");

        if (match.HitEffectDuration > 0)
        {
            var highlight = 6;
            _draw.DrawFilledRect(
                (int)match.Ball.X - match.Ball.Radius - highlight,
                (int)match.Ball.Y - match.Ball.Radius - highlight,
                match.Ball.Diameter + highlight * 2,
                match.Ball.Diameter + highlight * 2,
                255,
                240,
                120,
                120);
        }

        _draw.DrawFilledRect((int)match.Player.X, (int)match.Player.Y, Player.PaddleWidth, Player.PaddleHeight, 230, 230, 240);
        _draw.DrawFilledRect((int)match.Opponent.X, (int)match.Opponent.Y, Player.PaddleWidth, Player.PaddleHeight, 230, 230, 240);
        _draw.DrawFilledRect((int)match.Ball.X - match.Ball.Radius, (int)match.Ball.Y - match.Ball.Radius, match.Ball.Diameter, match.Ball.Diameter, 245, 210, 100);

        _draw.DrawText($"Difficulty: {_state.Difficulty}", 40, 20, 1, 210, 210, 210);
        _draw.DrawText($"Player {match.Player.Score}", 40, 50, 1, 245, 245, 245);
        _draw.DrawText($"Rival {match.Opponent.Score}", 520, 50, 1, 245, 245, 245);
        _draw.DrawText($"Rallies {match.RallyCount}", 300, 50, 1, 220, 220, 220);
        _draw.DrawText($"Ball:{match.Ball.X:F0},{match.Ball.Y:F0}", 40, 700, 1, 200, 200, 150);
        _draw.DrawText($"P:{match.Player.Y:F0} A:{match.Opponent.Y:F0}", 40, 728, 1, 200, 200, 150);
        _draw.DrawText(_state.StatusMessage, 180, 760, 1, 220, 220, 220);
    }

    private void DrawPauseOverlay()
    {
        _draw.DrawFilledRect(120, 260, 560, 260, 20, 20, 20, 200);
        _draw.DrawTextCentered("Paused", 0, 300, 800, 48, 2, 255, 255, 255);

        if (_tempMessageTimer <= 0f)
        {
            _draw.DrawTextCentered("Press Enter to resume,", 0, 360, 800, 6, 1, 220, 220, 220);
            _draw.DrawTextCentered("R to restart,", 0, 390, 800, 6, 1, 220, 220, 220);
            _draw.DrawTextCentered("Esc to return to menu.", 0, 420, 800, 6, 1, 220, 220, 220);
        }
}   
    private void DrawCountdownOverlay()
    {
        var count = Math.Max(1, (int)Math.Ceiling(_countdownSeconds));
        _draw.DrawFilledRect(220, 320, 360, 220, 10, 10, 10, 180);
        _draw.DrawTextCentered("Ready?", 220, 340, 360, 48, 2, 255, 255, 255);
        _draw.DrawTextCentered(count.ToString(), 220, 410, 360, 80, 5, 255, 225, 140);
    }

    private void DrawOverlay(string message)
    {
        _draw.DrawFilledRect(120, 260, 560, 260, 20, 20, 20, 200);
        _draw.DrawTextCentered(message, 120, 320, 560, 48, 1, 255, 255, 255);
        if (_tempMessageTimer <= 0f)
        {
        _draw.DrawTextCentered("Press R to restart,", 120, 350, 560, 6, 1, 200, 200, 200);
        _draw.DrawTextCentered("Enter to return to", 120, 380, 560, 6, 1, 200, 200, 200);
        _draw.DrawTextCentered("menu.", 120, 410, 560, 6, 1, 200, 200, 200);}
    }

    private void DrawStats()
    {
        _draw.DrawFilledRect(60, 60, 680, 680, 25, 60, 35);
        _draw.DrawText("Statistics", 180, 90, 2, 255, 255, 255);
        _draw.DrawText($"Matches played: {_gameData.MatchesPlayed}", 120, 180, 1, 230, 230, 230);
        _draw.DrawText($"Matches won: {_gameData.MatchesWon}", 120, 230, 1, 230, 230, 230);
        _draw.DrawText($"Personal best: {_gameData.PersonalBest}", 120, 280, 1, 230, 230, 230);
        _draw.DrawText($"Average rally: {_gameData.AverageRallyLength:F1}", 120, 330, 1, 230, 230, 230);
        _draw.DrawText($"Total rallies: {_gameData.TotalRallies}", 120, 380, 1, 230, 230, 230);

        if (_gameData.BestWin is { } bestWin)
        {
            _draw.DrawText("Best victory:", 120, 450, 1, 255, 255, 255);
            _draw.DrawText($"{bestWin.PlayerScore}-{bestWin.OpponentScore}, rallies {bestWin.RallyCount}", 120, 500, 1, 220, 220, 220);
        }
        else
        {
            _draw.DrawText("No victories recorded yet.", 120, 450, 1, 220, 220, 220);
        }

        if (_tempMessageTimer <= 0f)
        {
            _draw.DrawText("Press Enter or Escape to", 120, 605, 1, 200, 200, 200);
            _draw.DrawText("return to menu.", 120, 635, 1, 200, 200, 200);
        }
    }

    private void PrintHeader()
    {
        Console.Clear();
        Console.WriteLine("Tennis Rally Challenge");
        Console.WriteLine("Move with W/S or Up/Down. Press Enter to select menu options.");
        Console.WriteLine("The game saves your match history and performance automatically.");
        Console.WriteLine("Enjoy the rally!");
    }

    private string CreateWindowTitle()
    {
        var name = _state.CurrentPhase switch
        {
            GamePhase.Menu => "Menu",
            GamePhase.Difficulty => "Difficulty",
            GamePhase.Countdown => "Match Starting",
            GamePhase.Playing => "Live Match",
            GamePhase.Paused => "Paused",
            GamePhase.GameOver => "Match Complete",
            GamePhase.Stats => "Statistics",
            _ => "Tennis Rally Challenge",
        };

        return $"Tennis Rally Challenge - {name} - Best {_gameData.PersonalBest}";
    }

    private async Task<GameData> LoadGameDataAsync()
    {
        try
        {
            return await _saveManager.LoadAsync();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Unable to load save: {exception.Message}");
            return new GameData();
        }
    }

    private async Task SaveProgressAsync()
    {
        try
        {
            await _saveManager.SaveAsync(_gameData);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Unable to save progress: {exception.Message}");
        }
    }
}

internal readonly unsafe struct RenderContext
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly BitmapFont _font;
    private readonly HashSet<char> _unsupportedCharacters;

    public RenderContext(Sdl sdl, Renderer* renderer)
    {
        _sdl = sdl;
        _renderer = renderer;
        _unsupportedCharacters = new HashSet<char>();
        _sdl.RenderSetLogicalSize(_renderer, MatchState.CourtWidth, MatchState.CourtHeight);

        var fontAssetPath = Path.Combine(AppContext.BaseDirectory, "Assets", "PixelFont.json");
        if (File.Exists(fontAssetPath))
        {
                try
                {
                    _font = BitmapFont.Load(fontAssetPath);
                }
                catch
                {
                    _font = BitmapFont.CreateDefault();
                }
        }
        else
        {
            _font = BitmapFont.CreateDefault();
        }
    }

    public void Clear(byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        _sdl.RenderClear(_renderer);
    }

    public void DrawFilledRect(int x, int y, int width, int height, int r, int g, int b, byte a = 255)
    {
        _sdl.SetRenderDrawColor(_renderer, (byte)r, (byte)g, (byte)b, a);
        for (var row = y; row < y + height; row++)
        {
            _sdl.RenderDrawLine(_renderer, x, row, x + width, row);
        }
    }

    public void DrawText(string text, int x, int y, int scale, byte r, byte g, byte b)
    {
        var offset = 0;
        foreach (var character in text)
        {
            DrawCharacter(character, x + offset, y, scale, r, g, b);
            offset += (_font.GlyphWidth + 1) * 4 * scale;
        }
    }

    public int MeasureTextWidth(string text, int scale)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        return text.Length * (_font.GlyphWidth + 1) * 4 * scale - 4 * scale;
    }

    public int MeasureTextHeight(int scale)
    {
        return _font.GlyphHeight * 4 * scale;
    }

    public string TruncateTextToFit(string text, int maxWidth, int scale)
    {
        var ellipsis = "...";
        var ellipsisWidth = MeasureTextWidth(ellipsis, scale);
        var width = MeasureTextWidth(text, scale);

        if (width <= maxWidth)
        {
            return text;
        }

        var result = string.Empty;
        foreach (var character in text)
        {
            var candidate = result + character;
            if (MeasureTextWidth(candidate, scale) + ellipsisWidth > maxWidth)
            {
                break;
            }

            result = candidate;
        }

        return result + ellipsis;
    }

    public void DrawTextCentered(string text, int x, int y, int width, int height, int scale, byte r, byte g, byte b)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var fitted = TruncateTextToFit(text, width, scale);
        var textWidth = MeasureTextWidth(fitted, scale);
        var textHeight = MeasureTextHeight(scale);
        var textX = x + Math.Max(0, (width - textWidth) / 2);
        var textY = y + Math.Max(0, (height - textHeight) / 2);
        DrawText(fitted, textX, textY, scale, r, g, b);
    }

    public void DrawCourt()
    {
        DrawFilledRect(20, 20, MatchState.CourtWidth - 40, MatchState.CourtHeight - 40, 55, 132, 50);
        _sdl.SetRenderDrawColor(_renderer, 255, 255, 255, 220);
        DrawLine(400, 40, 400, 760);
        for (var i = 0; i < 12; i++)
        {
            DrawLine(400, 80 + i * 56, 400, 92 + i * 56);
        }

        DrawLine(60, 40, 60, 760);
        DrawLine(740, 40, 740, 760);
    }

    private void DrawCharacter(char character, int x, int y, int scale, byte r, byte g, byte b)
    {
        _sdl.SetRenderDrawColor(_renderer, r, g, b, 255);
        var symbol = char.ToUpperInvariant(character);

        if (symbol == ';')
        {
            symbol = ',';
        }

        if (!_font.TryGetGlyph(symbol, out var glyphRows))
        {
            _unsupportedCharacters.Add(symbol);
            return;
        }

        var blockSize = 4 * scale;
        for (var row = 0; row < glyphRows.Length; row++)
        {
            var glyphRow = glyphRows[row];
            for (var col = 0; col < glyphRow.Length; col++)
            {
                if (glyphRow[col] != '1')
                {
                    continue;
                }

                DrawFilledRect(x + col * blockSize, y + row * blockSize, blockSize, blockSize, r, g, b);
            }
        }
    }

    private void DrawLine(int x1, int y1, int x2, int y2)
    {
        _sdl.RenderDrawLine(_renderer, x1, y1, x2, y2);
    }

    public void Present()
    {
        _sdl.RenderPresent(_renderer);
    }
}
