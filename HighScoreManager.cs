using System;
using System.IO;
using System.Text.Json;

namespace TheAdventure;

public class HighScoreManager
{
    private const string HighScoreFile = "highscore.json";
    private int _currentHighScore = 0;
    private bool _isNewHighScore = false;
    
    public int CurrentHighScore => _currentHighScore;
    public bool IsNewHighScore => _isNewHighScore;
    
    public HighScoreManager()
    {
        LoadHighScore();
    }
    
    private void LoadHighScore()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, HighScoreFile);
        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                _currentHighScore = JsonSerializer.Deserialize<int>(json);
            }
            catch
            {
                _currentHighScore = 0;
            }
        }
        else
        {
            _currentHighScore = 0;
        }
    }
    
    public bool TrySetNewHighScore(int score)
    {
        if (score > _currentHighScore)
        {
            _currentHighScore = score;
            _isNewHighScore = true;
            SaveHighScore();
            return true;
        }
        _isNewHighScore = false;
        return false;
    }
    
    private void SaveHighScore()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, HighScoreFile);
        string json = JsonSerializer.Serialize(_currentHighScore);
        File.WriteAllText(path, json);
    }
    
    public void ResetNewHighScoreFlag()
    {
        _isNewHighScore = false;
    }
}