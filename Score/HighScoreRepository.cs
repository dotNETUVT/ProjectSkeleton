using System.IO;
using TheAdventure.Score;

namespace TheAdventure;

public class HighScoreRepository : IHighScoreRepository
{
    private const string HighScoreFile = "highscore.txt";

    public int Load()
    {
        if (!File.Exists(HighScoreFile))
            return 0;

        string content = File.ReadAllText(HighScoreFile);
        if (int.TryParse(content, out int savedHighScore))
        {
            return savedHighScore;
        }

        return 0;
    }

    public void Save(int score)
    {
        File.WriteAllText(HighScoreFile, score.ToString());
    }
}