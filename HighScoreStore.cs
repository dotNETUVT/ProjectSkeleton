namespace TheAdventure;

public sealed class HighScoreStore{
    private readonly string _filePath;
    private int _highScore;

    public HighScoreStore(string? filePath = null){
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "highscore.txt");
        _highScore = Load();
    }

    public int HighScore => _highScore;

    public bool RecordScore(int score){
        var improved = score > _highScore;

        if (improved){
            _highScore = score;
        }

        Save();
        return improved;
    }

    private int Load(){
        try{
            if (!File.Exists(_filePath)){
                return 0;
            }

            var text = File.ReadAllText(_filePath).Trim();
            return int.TryParse(text, out var score) && score >= 0 ? score : 0;
        }
        catch (IOException){
            return 0;
        }
    }

    private void Save(){
        try{
            File.WriteAllText(_filePath, _highScore.ToString());
        }
        catch (IOException ex){
            Console.WriteLine($"Could not save high score: {ex.Message}");
        }
    }
}