namespace TheAdventure;

public class CampaignGame
{
    private readonly GameState _gameState;
    private readonly BlackjackGame _currentGame;
    private Opponent _currentOpponent;
    private int _currentLevel;

    public enum CampaignPhase
    {
        OpeningStory,
        LevelIntro,
        Playing,
        LevelStory,
        CampaignWon,
        CampaignLost,
        CampaignLostStats
    }

    public CampaignPhase Phase { get; private set; } = CampaignPhase.OpeningStory;
    public GameState State => _gameState;
    public BlackjackGame Game => _currentGame;
    public Opponent CurrentOpponent => _currentOpponent;
    public int CurrentLevel => _currentLevel;
    public string? CampaignMessage { get; private set; }

    public CampaignGame(GameState gameState)
    {
        _gameState = gameState;
        _currentLevel = gameState.CurrentLevel;
        _currentOpponent = Levels.GetOpponent(_currentLevel);
        _gameState.OpponentBalance = _currentOpponent.StartingBalance;
        _gameState.IsCampaignMode = true;

        if (_currentLevel == 0 && _gameState.GamesPlayed == 0)
        {
            _gameState.CampaignStartTime = DateTime.Now;
            _gameState.CampaignEndTime = null;
        }

        _gameState.Save();

        _currentGame = new BlackjackGame(_gameState);

        if (_currentLevel == 0 && _gameState.GamesPlayed == 0)
        {
            Phase = CampaignPhase.OpeningStory;
            CampaignMessage = Levels.OpeningStory;
        }
        else
        {
            Phase = CampaignPhase.LevelIntro;
            CampaignMessage = $"LEVEL {_currentLevel + 1}: {_currentOpponent.Name}\n\n{_currentOpponent.Flavor}\n\nPress ENTER to start...";
        }
    }

    public void StartLevel()
    {
        if (Phase != CampaignPhase.OpeningStory && Phase != CampaignPhase.LevelIntro)
            return;

        Phase = CampaignPhase.Playing;
        CampaignMessage = null;
        _currentGame.ResetForNewLevel();
    }

    public void UpdateAfterRound()
    {
        if (_currentGame.Phase != BlackjackGame.GamePhase.Result && _currentGame.Phase != BlackjackGame.GamePhase.GameOver)
            return;

        if (_gameState.OpponentBalance <= 0)
        {
            if (_currentLevel >= Levels.Opponents.Length - 1)
            {
                Phase = CampaignPhase.CampaignWon;
                CampaignMessage = Levels.StorySegments[2];
                _gameState.CampaignLevelsCompleted = Levels.Opponents.Length;
                if (!_gameState.CampaignEndTime.HasValue)
                {
                    _gameState.CampaignEndTime = DateTime.Now;
                }
                _gameState.Save();
            }
            else
            {
                Phase = CampaignPhase.LevelStory;
                CampaignMessage = Levels.StorySegments[_currentLevel];
            }
        }
        else if (_gameState.Balance <= 0)
        {
            Phase = CampaignPhase.CampaignLost;
            CampaignMessage = $"Game Over! {_currentOpponent.Name} wins.\n\nYou lost with ${_gameState.Balance:F2}.\nPress ENTER to see final statistics or R to restart campaign.";

            if (!_gameState.CampaignEndTime.HasValue)
            {
                _gameState.CampaignEndTime = DateTime.Now;
            }

            _gameState.Save();
        }
    }

    public void ShowLossStats()
    {
        if (Phase != CampaignPhase.CampaignLost)
            return;

        Phase = CampaignPhase.CampaignLostStats;
        CampaignMessage = null;
    }

    public void AdvanceToNextLevel()
    {
        if (Phase != CampaignPhase.LevelStory)
            return;

        _currentLevel++;
        _gameState.CampaignLevelsCompleted++;

        if (_currentLevel >= Levels.Opponents.Length)
        {
            Phase = CampaignPhase.CampaignWon;
            CampaignMessage = Levels.StorySegments[2];
            _gameState.Save();
            return;
        }

        _currentOpponent = Levels.GetOpponent(_currentLevel);
        _gameState.CurrentLevel = _currentLevel;
        _gameState.OpponentBalance = _currentOpponent.StartingBalance;
        _gameState.Save();

        _currentGame.ResetForNewLevel();
        Phase = CampaignPhase.LevelIntro;
        CampaignMessage = $"LEVEL {_currentLevel + 1}: {_currentOpponent.Name}\n\n{_currentOpponent.Flavor}\n\nPress ENTER to start...";
    }

    public void RestartCampaign()
    {
        _currentGame.Restart();

        _gameState.Reset(resetStats: true);
        _currentLevel = 0;
        _currentOpponent = Levels.GetOpponent(_currentLevel);
        _gameState.CurrentLevel = _currentLevel;
        _gameState.OpponentBalance = _currentOpponent.StartingBalance;
        _gameState.IsCampaignMode = true;
        _gameState.CampaignEndTime = null;
        _gameState.Save();

        Phase = CampaignPhase.OpeningStory;
        CampaignMessage = Levels.OpeningStory;
    }
}
