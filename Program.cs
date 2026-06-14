using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Silk.NET.SDL;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        using WindowWordleGame game = new();
        game.Run();
    }
}

public sealed class WindowWordleGame : IDisposable
{
    private const int WindowWidth = 900;
    private const int WindowHeight = 760;
    private const int WordLength = 5;
    private const int MaxAttempts = 6;

    private const int TileSize = 58;
    private const int TileGap = 9;
    private const int BoardStartX = 282;
    private const int BoardStartY = 128;

    private const int KeyWidth = 46;
    private const int KeyHeight = 38;
    private const int KeyGap = 6;

    private readonly Sdl _sdl = new(new SdlContext());
    private readonly IWordQuestStatsStore _statsStore = new JsonWordQuestStatsStore();
    private readonly List<WindowGuessResult> _guesses = new();
    private readonly Random _random = new();

    private IntPtr _window;
    private IntPtr _renderer;
    private string _targetWord = string.Empty;
    private string _currentGuess = string.Empty;
    private bool _quitRequested;
    private bool _gameFinished;
    private bool _playerWon;
    private bool _statsSaved;
    private WordQuestStats _stats = new();

    private static readonly string[] WordBank =
    {
        "APPLE",
        "BRAVE",
        "CRANE",
        "DREAM",
        "EAGLE",
        "FLAME",
        "GRAPE",
        "HEART",
        "LIGHT",
        "MOUSE",
        "NURSE",
        "OCEAN",
        "PLANT",
        "QUEEN",
        "RIVER",
        "STONE",
        "TRAIN",
        "UNITY",
        "VOICE",
        "WATER"
    };

    public void Run()
    {
        _stats = _statsStore.LoadAsync().GetAwaiter().GetResult();
        _targetWord = WordBank[_random.Next(WordBank.Length)];

        InitializeSdl();

        Event ev = new();

        while (!_quitRequested)
        {
            while (_sdl.PollEvent(ref ev) != 0)
            {
                HandleEvent(ev);
            }

            if (_gameFinished && !_statsSaved)
            {
                SaveStatsAsync().GetAwaiter().GetResult();
                _statsSaved = true;
            }

            Render();
            _sdl.Delay(16);
        }
    }

    private void InitializeSdl()
    {
        int initResult = _sdl.Init(Sdl.InitVideo | Sdl.InitEvents | Sdl.InitTimer);

        if (initResult < 0)
        {
            throw new InvalidOperationException("Failed to initialize SDL.");
        }

        unsafe
        {
            _window = (IntPtr)_sdl.CreateWindow(
                "WordQuest - Wordle Clone",
                Sdl.WindowposCentered,
                Sdl.WindowposCentered,
                WindowWidth,
                WindowHeight,
                (uint)WindowFlags.Resizable
            );

            if (_window == IntPtr.Zero)
            {
                throw new InvalidOperationException("Failed to create SDL window.");
            }

            _renderer = (IntPtr)_sdl.CreateRenderer((Window*)_window, -1, (uint)RendererFlags.Accelerated);

            if (_renderer == IntPtr.Zero)
            {
                throw new InvalidOperationException("Failed to create SDL renderer.");
            }

            _sdl.RenderSetVSync((Renderer*)_renderer, 1);
            _sdl.RenderSetLogicalSize((Renderer*)_renderer, WindowWidth, WindowHeight);
        }
    }

    private void HandleEvent(Event ev)
    {
        if (ev.Type == (uint)EventType.Quit)
        {
            _quitRequested = true;
            return;
        }

        if (ev.Type != (uint)EventType.Keydown)
        {
            return;
        }

        int scancode = (int)ev.Key.Keysym.Scancode;

        switch (scancode)
        {
            case 41:
                _quitRequested = true;
                break;

            case 40:
                SubmitGuess();
                break;

            case 42:
                RemoveLastLetter();
                break;

            default:
                AddLetterFromScancode(scancode);
                break;
        }
    }

    private void AddLetterFromScancode(int scancode)
    {
        if (_gameFinished || _currentGuess.Length >= WordLength)
        {
            return;
        }

        char? letter = ConvertScancodeToLetter(scancode);

        if (letter.HasValue)
        {
            _currentGuess += letter.Value;
        }
    }

    private static char? ConvertScancodeToLetter(int scancode)
    {
        if (scancode is >= 4 and <= 29)
        {
            return (char)('A' + scancode - 4);
        }

        return null;
    }

    private void RemoveLastLetter()
    {
        if (_gameFinished || _currentGuess.Length == 0)
        {
            return;
        }

        _currentGuess = _currentGuess[..^1];
    }

    private void SubmitGuess()
    {
        if (_gameFinished || _currentGuess.Length != WordLength)
        {
            return;
        }

        WindowGuessResult result = CheckGuess(_currentGuess);
        _guesses.Add(result);

        if (result.IsCorrect)
        {
            _gameFinished = true;
            _playerWon = true;
        }
        else if (_guesses.Count >= MaxAttempts)
        {
            _gameFinished = true;
            _playerWon = false;
        }

        _currentGuess = string.Empty;
    }

    private WindowGuessResult CheckGuess(string guess)
    {
        TileFeedback[] feedback = Enumerable
            .Repeat(TileFeedback.Absent, WordLength)
            .ToArray();

        bool[] usedLetters = new bool[WordLength];

        for (int i = 0; i < WordLength; i++)
        {
            if (guess[i] == _targetWord[i])
            {
                feedback[i] = TileFeedback.Correct;
                usedLetters[i] = true;
            }
        }

        for (int i = 0; i < WordLength; i++)
        {
            if (feedback[i] == TileFeedback.Correct)
            {
                continue;
            }

            int matchingIndex = FindAvailableMatchingLetter(guess[i], usedLetters);

            if (matchingIndex >= 0)
            {
                feedback[i] = TileFeedback.Present;
                usedLetters[matchingIndex] = true;
            }
        }

        return new WindowGuessResult(guess, feedback);
    }

    private int FindAvailableMatchingLetter(char letter, bool[] usedLetters)
    {
        for (int i = 0; i < WordLength; i++)
        {
            if (!usedLetters[i] && _targetWord[i] == letter)
            {
                return i;
            }
        }

        return -1;
    }

    private async Task SaveStatsAsync()
    {
        int score = _playerWon ? (MaxAttempts - _guesses.Count + 1) * 100 : 0;

        WordQuestStats updatedStats = _stats with
        {
            GamesPlayed = _stats.GamesPlayed + 1,
            GamesWon = _playerWon ? _stats.GamesWon + 1 : _stats.GamesWon,
            BestScore = Math.Max(_stats.BestScore, score)
        };

        await _statsStore.SaveAsync(updatedStats);
        _stats = updatedStats;
    }

    private void Render()
    {
        unsafe
        {
            Renderer* renderer = (Renderer*)_renderer;

            SetColor(232, 238, 242, 255);
            _sdl.RenderClear(renderer);

            DrawBackgroundPanels();
            DrawTitle();
            DrawBoard();
            DrawKeyboard();
            DrawStatsPanel();
            DrawInstructions();

            if (_gameFinished)
            {
                DrawEndMessage();
            }

            _sdl.RenderPresent(renderer);
        }
    }

    private void DrawBackgroundPanels()
    {
        FillRectangle(236, 108, 428, 412, new Rgba(246, 249, 250, 255));
        DrawRectangle(236, 108, 428, 412, new Rgba(190, 203, 210, 255));

        FillRectangle(130, 540, 640, 158, new Rgba(246, 249, 250, 255));
        DrawRectangle(130, 540, 640, 158, new Rgba(190, 203, 210, 255));
    }

    private void DrawTitle()
    {
        DrawText("WORDQUEST", 305, 35, 5, new Rgba(35, 71, 95, 255));
        DrawText("GUESS THE WORD", 352, 82, 2, new Rgba(91, 115, 130, 255));
    }

    private void DrawBoard()
    {
        for (int row = 0; row < MaxAttempts; row++)
        {
            string word = GetWordForRow(row);
            IReadOnlyList<TileFeedback>? feedback = row < _guesses.Count ? _guesses[row].Feedback : null;

            for (int col = 0; col < WordLength; col++)
            {
                int x = BoardStartX + col * (TileSize + TileGap);
                int y = BoardStartY + row * (TileSize + TileGap);

                TileFeedback tileFeedback = feedback is null ? TileFeedback.Empty : feedback[col];
                Rgba color = GetTileColor(tileFeedback);

                FillRectangle(x, y, TileSize, TileSize, color);
                DrawRectangle(x, y, TileSize, TileSize, new Rgba(114, 130, 139, 255));

                if (col < word.Length)
                {
                    Rgba letterColor = tileFeedback == TileFeedback.Empty
                        ? new Rgba(35, 71, 95, 255)
                        : new Rgba(255, 255, 255, 255);

                    DrawText(word[col].ToString(), x + 18, y + 14, 4, letterColor);
                }
            }
        }
    }

    private string GetWordForRow(int row)
    {
        if (row < _guesses.Count)
        {
            return _guesses[row].Guess;
        }

        if (row == _guesses.Count && !_gameFinished)
        {
            return _currentGuess;
        }

        return string.Empty;
    }

    private void DrawKeyboard()
    {
        DrawKeyboardRow("QWERTYUIOP", 191, 568);
        DrawKeyboardRow("ASDFGHJKL", 218, 615);
        DrawKeyboardRow("ZXCVBNM", 272, 662);
    }

    private void DrawKeyboardRow(string letters, int startX, int y)
    {
        for (int i = 0; i < letters.Length; i++)
        {
            char letter = letters[i];
            int x = startX + i * (KeyWidth + KeyGap);

            TileFeedback feedback = GetKeyboardFeedback(letter);
            Rgba keyColor = GetKeyboardColor(feedback);

            FillRectangle(x, y, KeyWidth, KeyHeight, keyColor);
            DrawRectangle(x, y, KeyWidth, KeyHeight, new Rgba(105, 121, 130, 255));

            Rgba textColor = feedback == TileFeedback.Empty
                ? new Rgba(35, 71, 95, 255)
                : new Rgba(255, 255, 255, 255);

            DrawText(letter.ToString(), x + 14, y + 10, 3, textColor);
        }
    }

    private TileFeedback GetKeyboardFeedback(char letter)
    {
        TileFeedback bestFeedback = TileFeedback.Empty;

        foreach (WindowGuessResult guess in _guesses)
        {
            for (int i = 0; i < guess.Guess.Length; i++)
            {
                if (guess.Guess[i] != letter)
                {
                    continue;
                }

                TileFeedback currentFeedback = guess.Feedback[i];

                if (currentFeedback == TileFeedback.Correct)
                {
                    return TileFeedback.Correct;
                }

                if (currentFeedback == TileFeedback.Present)
                {
                    bestFeedback = TileFeedback.Present;
                }
                else if (currentFeedback == TileFeedback.Absent && bestFeedback == TileFeedback.Empty)
                {
                    bestFeedback = TileFeedback.Absent;
                }
            }
        }

        return bestFeedback;
    }

    private static Rgba GetTileColor(TileFeedback feedback)
    {
        return feedback switch
        {
            TileFeedback.Correct => new Rgba(76, 155, 106, 255),
            TileFeedback.Present => new Rgba(224, 178, 70, 255),
            TileFeedback.Absent => new Rgba(111, 105, 132, 255),
            TileFeedback.Empty => new Rgba(222, 230, 232, 255),
            _ => new Rgba(222, 230, 232, 255)
        };
    }

    private static Rgba GetKeyboardColor(TileFeedback feedback)
    {
        return feedback switch
        {
            TileFeedback.Correct => new Rgba(76, 155, 106, 255),
            TileFeedback.Present => new Rgba(224, 178, 70, 255),
            TileFeedback.Absent => new Rgba(111, 105, 132, 255),
            TileFeedback.Empty => new Rgba(207, 218, 223, 255),
            _ => new Rgba(207, 218, 223, 255)
        };
    }

    private void DrawStatsPanel()
    {
        FillRectangle(62, 150, 155, 116, new Rgba(246, 249, 250, 255));
        DrawRectangle(62, 150, 155, 116, new Rgba(151, 168, 176, 255));
        DrawText("STATS", 86, 168, 3, new Rgba(35, 71, 95, 255));
        DrawText($"PLAYED {_stats.GamesPlayed}", 80, 205, 2, new Rgba(91, 115, 130, 255));
        DrawText($"WON {_stats.GamesWon}", 80, 230, 2, new Rgba(91, 115, 130, 255));

        FillRectangle(683, 150, 155, 116, new Rgba(246, 249, 250, 255));
        DrawRectangle(683, 150, 155, 116, new Rgba(151, 168, 176, 255));
        DrawText("SCORE", 705, 168, 3, new Rgba(35, 71, 95, 255));
        DrawText($"BEST {_stats.BestScore}", 704, 205, 2, new Rgba(91, 115, 130, 255));

        int attemptNumber = _gameFinished ? _guesses.Count : _guesses.Count + 1;
        DrawText($"TRY {attemptNumber}", 704, 230, 2, new Rgba(91, 115, 130, 255));
    }

    private void DrawInstructions()
    {
        DrawText("ENTER SUBMIT", 78, 472, 2, new Rgba(91, 115, 130, 255));
        DrawText("BACKSPACE DELETE", 78, 497, 2, new Rgba(91, 115, 130, 255));
        DrawText("ESC QUIT", 705, 497, 2, new Rgba(91, 115, 130, 255));
    }

    private void DrawEndMessage()
    {
        string message = _playerWon ? "YOU WON" : "YOU LOST";
        string wordMessage = _playerWon ? $"SCORE {(MaxAttempts - _guesses.Count + 1) * 100}" : $"WORD {_targetWord}";

        Rgba messageColor = _playerWon
            ? new Rgba(76, 155, 106, 255)
            : new Rgba(111, 105, 132, 255);

        FillRectangle(248, 525, 404, 42, messageColor);
        DrawText(message, 285, 537, 3, new Rgba(255, 255, 255, 255));
        DrawText(wordMessage, 455, 537, 3, new Rgba(255, 255, 255, 255));
    }

    private void DrawText(string text, int x, int y, int scale, Rgba color)
    {
        int currentX = x;

        foreach (char character in text.ToUpperInvariant())
        {
            if (character == ' ')
            {
                currentX += 4 * scale;
                continue;
            }

            string[] pattern = FontPatterns.GetPattern(character);

            for (int row = 0; row < pattern.Length; row++)
            {
                for (int col = 0; col < pattern[row].Length; col++)
                {
                    if (pattern[row][col] == '1')
                    {
                        FillRectangle(currentX + col * scale, y + row * scale, scale, scale, color);
                    }
                }
            }

            currentX += 6 * scale;
        }
    }

    private void FillRectangle(int x, int y, int width, int height, Rgba color)
    {
        unsafe
        {
            Renderer* renderer = (Renderer*)_renderer;
            SetColor(color.Red, color.Green, color.Blue, color.Alpha);

            for (int currentY = y; currentY < y + height; currentY++)
            {
                _sdl.RenderDrawLine(renderer, x, currentY, x + width, currentY);
            }
        }
    }

    private void DrawRectangle(int x, int y, int width, int height, Rgba color)
    {
        unsafe
        {
            Renderer* renderer = (Renderer*)_renderer;
            SetColor(color.Red, color.Green, color.Blue, color.Alpha);

            _sdl.RenderDrawLine(renderer, x, y, x + width, y);
            _sdl.RenderDrawLine(renderer, x, y + height, x + width, y + height);
            _sdl.RenderDrawLine(renderer, x, y, x, y + height);
            _sdl.RenderDrawLine(renderer, x + width, y, x + width, y + height);
        }
    }

    private void SetColor(byte red, byte green, byte blue, byte alpha)
    {
        unsafe
        {
            _sdl.SetRenderDrawColor((Renderer*)_renderer, red, green, blue, alpha);
        }
    }

    public void Dispose()
    {
        unsafe
        {
            if (_renderer != IntPtr.Zero)
            {
                _sdl.DestroyRenderer((Renderer*)_renderer);
                _renderer = IntPtr.Zero;
            }

            if (_window != IntPtr.Zero)
            {
                _sdl.DestroyWindow((Window*)_window);
                _window = IntPtr.Zero;
            }
        }

        _sdl.Quit();
    }
}

public interface IWordQuestStatsStore
{
    Task<WordQuestStats> LoadAsync();
    Task SaveAsync(WordQuestStats stats);
}

public sealed class JsonWordQuestStatsStore : IWordQuestStatsStore
{
    private const string FileName = "wordquest_stats.json";

    public async Task<WordQuestStats> LoadAsync()
    {
        if (!File.Exists(FileName))
        {
            return new WordQuestStats();
        }

        string json = await File.ReadAllTextAsync(FileName);
        WordQuestStats? stats = JsonSerializer.Deserialize<WordQuestStats>(json);

        return stats ?? new WordQuestStats();
    }

    public async Task SaveAsync(WordQuestStats stats)
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(stats, options);
        await File.WriteAllTextAsync(FileName, json);
    }
}

public sealed record WordQuestStats
{
    public int GamesPlayed { get; init; }
    public int GamesWon { get; init; }
    public int BestScore { get; init; }
}

public sealed record WindowGuessResult(string Guess, IReadOnlyList<TileFeedback> Feedback)
{
    public bool IsCorrect => Feedback.All(feedback => feedback == TileFeedback.Correct);
}

public readonly record struct Rgba(byte Red, byte Green, byte Blue, byte Alpha);

public enum TileFeedback
{
    Empty,
    Absent,
    Present,
    Correct
}

public static class FontPatterns
{
    public static string[] GetPattern(char character)
    {
        return character switch
        {
            'A' => new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" },
            'B' => new[] { "11110", "10001", "10001", "11110", "10001", "10001", "11110" },
            'C' => new[] { "01111", "10000", "10000", "10000", "10000", "10000", "01111" },
            'D' => new[] { "11110", "10001", "10001", "10001", "10001", "10001", "11110" },
            'E' => new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" },
            'F' => new[] { "11111", "10000", "10000", "11110", "10000", "10000", "10000" },
            'G' => new[] { "01111", "10000", "10000", "10011", "10001", "10001", "01111" },
            'H' => new[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" },
            'I' => new[] { "11111", "00100", "00100", "00100", "00100", "00100", "11111" },
            'J' => new[] { "00111", "00010", "00010", "00010", "00010", "10010", "01100" },
            'K' => new[] { "10001", "10010", "10100", "11000", "10100", "10010", "10001" },
            'L' => new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" },
            'M' => new[] { "10001", "11011", "10101", "10101", "10001", "10001", "10001" },
            'N' => new[] { "10001", "11001", "10101", "10011", "10001", "10001", "10001" },
            'O' => new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" },
            'P' => new[] { "11110", "10001", "10001", "11110", "10000", "10000", "10000" },
            'Q' => new[] { "01110", "10001", "10001", "10001", "10101", "10010", "01101" },
            'R' => new[] { "11110", "10001", "10001", "11110", "10100", "10010", "10001" },
            'S' => new[] { "01111", "10000", "10000", "01110", "00001", "00001", "11110" },
            'T' => new[] { "11111", "00100", "00100", "00100", "00100", "00100", "00100" },
            'U' => new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" },
            'V' => new[] { "10001", "10001", "10001", "10001", "10001", "01010", "00100" },
            'W' => new[] { "10001", "10001", "10001", "10101", "10101", "10101", "01010" },
            'X' => new[] { "10001", "10001", "01010", "00100", "01010", "10001", "10001" },
            'Y' => new[] { "10001", "10001", "01010", "00100", "00100", "00100", "00100" },
            'Z' => new[] { "11111", "00001", "00010", "00100", "01000", "10000", "11111" },
            '0' => new[] { "01110", "10001", "10011", "10101", "11001", "10001", "01110" },
            '1' => new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" },
            '2' => new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" },
            '3' => new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" },
            '4' => new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" },
            '5' => new[] { "11111", "10000", "10000", "11110", "00001", "00001", "11110" },
            '6' => new[] { "01110", "10000", "10000", "11110", "10001", "10001", "01110" },
            '7' => new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" },
            '8' => new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" },
            '9' => new[] { "01110", "10001", "10001", "01111", "00001", "00001", "01110" },
            '-' => new[] { "00000", "00000", "00000", "11111", "00000", "00000", "00000" },
            _ => new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" }
        };
    }
}