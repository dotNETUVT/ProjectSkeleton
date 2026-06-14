using System;
using System.Linq;

namespace TheAdventure;

public interface IWordProvider
{
    string GetRandomWord();
    bool IsValidGuess(string guess);
}

public sealed class WordProvider : IWordProvider
{
    private static readonly string[] Words =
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

    private readonly Random _random = new();

    public string GetRandomWord()
    {
        return Words[_random.Next(Words.Length)];
    }

    public bool IsValidGuess(string guess)
    {
        return guess.Length == 5 && guess.All(char.IsLetter);
    }
}