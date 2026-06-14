namespace TheAdventure;

public sealed class GameState
{
    public GameStatus Status { get; private set; }
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int HighScore { get; private set; }

    public GameState(int lives, int highScore)
    {
        Status = GameStatus.Running;
        Score = 0;
        Lives = lives;
        HighScore = highScore;
    }

    public void AddPearl()
    {
        Score++;
    }

    public void LoseLife()
    {
        if (Lives > 0)
        {
            Lives--;
        }

        if (Lives == 0)
        {
            Status = GameStatus.Lost;
        }
    }

    public void Win()
    {
        Status = GameStatus.Won;
    }

    public bool TryUpdateHighScore()
    {
        if (Score <= HighScore)
        {
            return false;
        }

        HighScore = Score;
        return true;
    }
}