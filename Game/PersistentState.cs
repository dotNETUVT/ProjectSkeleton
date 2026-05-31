using System;
using System.Collections.Generic;
using System.Text;

namespace Snake.Game;

public static class PersistentState
{
    // AI-generated
    private static string GetSavePath()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "NETSnake", "highscore.txt");
    }
    // end AI-generated

    public static void SaveHighScore(int score)
    {
        try
        {
            string path = GetSavePath();
            string directory = Path.GetDirectoryName(path) ?? throw new InvalidOperationException("Appdata not found or something weird happened.");

            // create directory if it doesnt exist
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, score.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to save high score: {ex.Message}");
        }
    }

    public static int LoadHighScore()
    {
        try
        {
            string path = GetSavePath();

            // if it exists, return it
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                if (int.TryParse(content, out int score))
                {
                    return score;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load high score: {ex.Message}");
        }

        return 0; // else just set to 0
    }
}