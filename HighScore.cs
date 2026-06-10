namespace SnakeGame;

//this exceptions is for when the high score file cannot be read or written 
public class high_score_exception : Exception
{
    public high_score_exception(string message, Exception inner)
        : base(message, inner)
    {
    }
}

//reads and writes the highscore to a file highscore.txt
public class high_score_store
{
    private readonly string _path;

    public high_score_store(string file_name) => _path = file_name;

    public int Load()
    {
        try
        {
            if (!File.Exists(_path))
                return 0;

            string text = File.ReadAllText(_path);
            return int.TryParse(text, out int value) ? value : 0;
        }
        catch (IOException ex)
        {
            throw new high_score_exception($"the high score cannot be read from'{_path}'.", ex);
        }
    }

    public void save(int score)
    {
        try
        {
            File.WriteAllText(_path, score.ToString());
        }
        catch (IOException ex)
        {
            throw new high_score_exception($"the high score cannot be written to '{_path}'.", ex);
        }
    }
}
