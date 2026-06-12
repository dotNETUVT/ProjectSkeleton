namespace TheAdventure;

//Persistenta highsocre-ului
public sealed class HighScoreStore
{
    private readonly string _path;
    public int HighScore { get; private set; }

    public HighScoreStore(string path)
    {
        _path = path;
        Load();
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_path)) return;
            var text = File.ReadAllText(_path).Trim();
            if (int.TryParse(text, out var score) && score >= 0)
            {
                HighScore = score;
            }
        }
        catch
        {
            //daca lipseste/se arunca exceptie, scorul este luat ca 0
            HighScore = 0;
        }
    }


    //returneaza true daca scorul este mai mare decat recordul
    public bool Submit(int score)
    {
        if (score <= HighScore) return false;
        HighScore = score;
        try
        {
            File.WriteAllText(_path, score.ToString());
        }
        catch
        {
            //daca se arunca exceptie scorul este pastrat in memorie ca highscore
        }
        return true;
    }
}
