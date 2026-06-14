using System;
using System.IO;

namespace TheAdventure;
//para la persistencia de datos
public class SaveGameException : Exception
{
    public SaveGameException(string message, Exception innerException)
        : base(message, innerException) { }
}

public interface ISaveService
{
    double LoadHighScore();
    void SaveHighScore(double newTime);
}

public class ScoreManager : ISaveService
{
    private const string FilePath = "highscore.txt";

    public double LoadHighScore()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return double.MaxValue; 
            }

            string content = File.ReadAllText(FilePath);
            if (double.TryParse(content, out double savedScore))
            {
                return savedScore;
            }
            return double.MaxValue;
        }
        catch (IOException ex)
        {
            throw new SaveGameException("Failed to read high score file.", ex);
        }
    }

    public void SaveHighScore(double newTime)
    {
        try
        {
            File.WriteAllText(FilePath, newTime.ToString("F2"));
        }
        catch (IOException ex)
        {
            throw new SaveGameException("Failed to write high score file.", ex);
        }
    }
}