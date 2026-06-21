using System;
using System.IO;

namespace RogueGame.Core;

public class SaveManager : IDisposable
{
    private const string FileName = "highscore.txt";
    private bool _disposed;

    public int LoadHighScore()
    {
        try
        {
            if (!File.Exists(FileName)) return 0;
            string content = File.ReadAllText(FileName).Trim();
            return int.TryParse(content, out int score) ? score : 0;
        }
        catch
        {
            return 0; // Return fallback safely if file is locked
        }
    }

    public void SaveHighScore(int score)
    {
        try
        {
            int currentHigh = LoadHighScore();
            if (score > currentHigh)
            {
                File.WriteAllText(FileName, score.ToString());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save score: {ex.Message}");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}
