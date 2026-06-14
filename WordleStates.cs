using System;
using System.Collections.Generic;

namespace TheAdventure;

public enum LetterState
{
    Absent,
    Present,
    Correct
}

public class WordleState
{
    public const int WordLength = 5;
    public const int MaxAttempts = 6;
    public string SecretWord { get; }
    public List<string> Guesses { get; } = new();
    public List<LetterState[]> Results { get; } = new();
    public string CurrentInput { get; private set; } = "";
    public bool IsWon { get; private set; }
    public bool IsLost => !IsWon && Guesses.Count >= MaxAttempts;

    public WordleState(string secret)
    {
        SecretWord = secret.ToUpperInvariant();
    }

    public void AddLetter(char c)
    {
        if (CurrentInput.Length >= WordLength) return;
        CurrentInput += char.ToUpperInvariant(c);
    }

    public void Backspace()
    {
        if (CurrentInput.Length == 0) return;
        CurrentInput = CurrentInput[..^1];
    }

    public void HandleKey(KeyCode key)
    {
        if (IsWon || IsLost)
            return;

        if (key == KeyCode.Backspace)
        {
            Backspace();
            return;
        }

        if (key == KeyCode.Return)
        {
            Submit();
            return;
        }

        char? c = key switch
        {
            KeyCode.A => 'A',
            KeyCode.B => 'B',
            KeyCode.C => 'C',
            KeyCode.D => 'D',
            KeyCode.E => 'E',
            KeyCode.F => 'F',
            KeyCode.G => 'G',
            KeyCode.H => 'H',
            KeyCode.I => 'I',
            KeyCode.J => 'J',
            KeyCode.K => 'K',
            KeyCode.L => 'L',
            KeyCode.M => 'M',
            KeyCode.N => 'N',
            KeyCode.O => 'O',
            KeyCode.P => 'P',
            KeyCode.Q => 'Q',
            KeyCode.R => 'R',
            KeyCode.S => 'S',
            KeyCode.T => 'T',
            KeyCode.U => 'U',
            KeyCode.V => 'V',
            KeyCode.W => 'W',
            KeyCode.X => 'X',
            KeyCode.Y => 'Y',
            KeyCode.Z => 'Z',
            _ => null
        };

        if (c != null)
            AddLetter(c.Value);
    }

    public void Submit()
    {
        if (CurrentInput.Length != WordLength)
            return;

        string guess = CurrentInput;

        Guesses.Add(guess);
        Results.Add(EvaluateGuess(guess));

        if (guess == SecretWord)
            IsWon = true;

        CurrentInput = "";
    }

    public LetterState[] EvaluateGuess(string guess)
    {
        var result = new LetterState[WordLength];
        var secret = SecretWord.ToCharArray();
        var used = new bool[WordLength];

        for (int i = 0; i < WordLength; i++)
        {
            if (guess[i] == secret[i])
            {
                result[i] = LetterState.Correct;
                used[i] = true;
            }
        }

        for (int i = 0; i < WordLength; i++)
        {
            if (result[i] == LetterState.Correct)
            {
                continue;
            }
            result[i] = LetterState.Absent;

            for (int j = 0; j < WordLength; j++)
            {
                if (!used[j] && guess[i] == secret[j])
                {
                    result[i] = LetterState.Present;
                    used[j] = true;
                    break;
                }
            }
        }

        return result;
    }
}