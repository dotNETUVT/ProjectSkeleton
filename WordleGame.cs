using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TheAdventure;

public sealed class WordleGame
{
    private const int WordLength = 5;
    private const int MaxAttempts = 6;

    private readonly IWordProvider _wordProvider;
    private readonly IScoreService _scoreService;
    private readonly List<GuessResult> _guesses = new();

    private string _targetWord = string.Empty;
    private GameStatus _status = GameStatus.Playing;
    private GameStats _stats = new();

    public WordleGame(IWordProvider wordProvider, IScoreService scoreService)
    {
        _wordProvider = wordProvider;
        _scoreService = scoreService;
    }

    public async Task RunAsync()
    {
        _targetWord = _wordProvider.GetRandomWord();
        _stats = await _scoreService.LoadAsync();

        RenderWelcome();

        while (_status == GameStatus.Playing)
        {
            RenderBoard();

            string guess = ReadGuess();
            GuessResult result = CheckGuess(guess);
            _guesses.Add(result);

            UpdateGameStatus(result);
        }

        RenderBoard();
        await FinishGameAsync();
    }

    private void RenderWelcome()
    {
        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("             WORDQUEST");
        Console.WriteLine("================================");
        Console.WriteLine();
        Console.WriteLine("Guess the hidden 5-letter word.");
        Console.WriteLine("You have 6 attempts.");
        Console.WriteLine();
        Console.WriteLine("Feedback:");
        Console.WriteLine("  G = correct letter and correct position");
        Console.WriteLine("  Y = correct letter but wrong position");
        Console.WriteLine("  X = letter is not in the word");
        Console.WriteLine();
        Console.WriteLine("Saved stats:");
        Console.WriteLine($"  Games played: {_stats.GamesPlayed}");
        Console.WriteLine($"  Games won:    {_stats.GamesWon}");
        Console.WriteLine($"  Win rate:     {_stats.WinRate:F1}%");

        if (_stats.BestScore > 0)
        {
            Console.WriteLine($"  Best score:   {_stats.BestScore}");
        }

        Console.WriteLine();
        Console.WriteLine("Press ENTER to start.");
        Console.ReadLine();
    }

    private void RenderBoard()
    {
        Console.Clear();
        Console.WriteLine("WORDQUEST");
        Console.WriteLine("---------");
        Console.WriteLine();

        for (int row = 0; row < MaxAttempts; row++)
        {
            if (row < _guesses.Count)
            {
                GuessResult guess = _guesses[row];
                Console.WriteLine($"{guess.Guess}   {FormatFeedback(guess.Feedback)}");
            }
            else
            {
                Console.WriteLine("_ _ _ _ _   _ _ _ _ _");
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Attempt {_guesses.Count + 1}/{MaxAttempts}");
        Console.WriteLine();
    }

    private string ReadGuess()
    {
        while (true)
        {
            Console.Write("Enter guess: ");
            string? input = Console.ReadLine();

            string guess = (input ?? string.Empty).Trim().ToUpperInvariant();

            if (_wordProvider.IsValidGuess(guess))
            {
                return guess;
            }

            Console.WriteLine("Invalid guess. Please enter exactly 5 letters.");
        }
    }

    private GuessResult CheckGuess(string guess)
    {
        LetterFeedback[] feedback = Enumerable
            .Repeat(LetterFeedback.Absent, WordLength)
            .ToArray();

        bool[] usedTargetLetters = new bool[WordLength];

        for (int i = 0; i < WordLength; i++)
        {
            if (guess[i] == _targetWord[i])
            {
                feedback[i] = LetterFeedback.Correct;
                usedTargetLetters[i] = true;
            }
        }

        for (int i = 0; i < WordLength; i++)
        {
            if (feedback[i] == LetterFeedback.Correct)
            {
                continue;
            }

            int matchingIndex = FindAvailableMatchingLetter(guess[i], usedTargetLetters);

            if (matchingIndex >= 0)
            {
                feedback[i] = LetterFeedback.Present;
                usedTargetLetters[matchingIndex] = true;
            }
        }

        return new GuessResult(guess, feedback);
    }

    private int FindAvailableMatchingLetter(char letter, bool[] usedTargetLetters)
    {
        for (int i = 0; i < WordLength; i++)
        {
            if (!usedTargetLetters[i] && _targetWord[i] == letter)
            {
                return i;
            }
        }

        return -1;
    }

    private void UpdateGameStatus(GuessResult result)
    {
        if (result.IsCorrect)
        {
            _status = GameStatus.Won;
            return;
        }

        if (_guesses.Count >= MaxAttempts)
        {
            _status = GameStatus.Lost;
        }
    }

    private async Task FinishGameAsync()
    {
        int score = CalculateScore();

        Console.WriteLine();

        switch (_status)
        {
            case GameStatus.Won:
                Console.WriteLine("You won!");
                Console.WriteLine($"Score: {score}");
                break;

            case GameStatus.Lost:
                Console.WriteLine("You lost!");
                Console.WriteLine($"The word was: {_targetWord}");
                Console.WriteLine("Score: 0");
                score = 0;
                break;

            case GameStatus.Playing:
                throw new InvalidOperationException("The game cannot finish while it is still running.");

            default:
                throw new ArgumentOutOfRangeException(nameof(_status), "Unknown game status.");
        }

        GameStats updatedStats = _stats with
        {
            GamesPlayed = _stats.GamesPlayed + 1,
            GamesWon = _status == GameStatus.Won ? _stats.GamesWon + 1 : _stats.GamesWon,
            BestScore = Math.Max(_stats.BestScore, score)
        };

        await _scoreService.SaveAsync(updatedStats);

        Console.WriteLine();
        Console.WriteLine("Stats saved to disk.");
        Console.WriteLine("Press ENTER to exit.");
        Console.ReadLine();
    }

    private int CalculateScore()
    {
        if (_status != GameStatus.Won)
        {
            return 0;
        }

        int attemptsUsed = _guesses.Count;
        return (MaxAttempts - attemptsUsed + 1) * 100;
    }

    private string FormatFeedback(IReadOnlyList<LetterFeedback> feedback)
    {
        return string.Join(" ", feedback.Select(ToSymbol));
    }

    private static string ToSymbol(LetterFeedback feedback)
    {
        return feedback switch
        {
            LetterFeedback.Correct => "G",
            LetterFeedback.Present => "Y",
            LetterFeedback.Absent => "X",
            _ => "?"
        };
    }
}