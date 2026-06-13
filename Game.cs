using TheAdventure.Entities;
using TheAdventure.Exceptions;
using TheAdventure.GameState;
using TheAdventure.Map;
using TheAdventure.Rendering;
using TheAdventure.Services;

namespace TheAdventure;

public class Game
{
    private const double MoveIntervalMs = 120;

    private SdlRenderer renderer;
    private ScoreService scoreService;

    private GameStatus status = GameStatus.MainMenu;
    private int currentLevelIndex;
    private DungeonMap? map;
    private Player? player;
    private List<Monster> monsters = new List<Monster>();
    private IReadOnlyList<ScoreEntry> highScores = new List<ScoreEntry>();

    private int totalScore;
    private int levelsCompleted;


    private (int rowOffset, int colOffset)? moveRequest;
    private bool confirmPressed;
    private bool escapePressed;

    private double timeSinceLastMoveMs;


    private Task pendingScoreSave = Task.CompletedTask;

    public bool ShouldQuit { get; private set; }

    public Game(SdlRenderer renderer, ScoreService scoreService)
    {
        this.renderer = renderer;
        this.scoreService = scoreService;
    }


    public async Task InitialiseAsync()
    {
        try
        {
            highScores = await scoreService.LoadAsync();
        }
        catch (ScorePersistenceException)
        {
            highScores = new List<ScoreEntry>();
        }
    }


    public void HandleInput(bool up, bool down, bool left, bool right, bool enterPressed, bool escapePressed)
    {

        if (moveRequest == null)
        {
            if (up)
            {
                moveRequest = (-1, 0);
            }
            else if (down)
            {
                moveRequest = (1, 0);
            }
            else if (left)
            {
                moveRequest = (0, -1);
            }
            else if (right)
            {
                moveRequest = (0, 1);
            }
        }

        if (enterPressed)
        {
            confirmPressed = true;
        }

        if (escapePressed)
        {
            this.escapePressed = true;
        }
    }

    public void Update(double elapsedMs)
    {
        var move = moveRequest;
        var confirm = confirmPressed;
        var escape = escapePressed;

        moveRequest = null;
        confirmPressed = false;
        escapePressed = false;

        if (escape)
        {
            if (status == GameStatus.MainMenu)
            {
                ShouldQuit = true;
            }
            else
            {
                status = GameStatus.MainMenu;
            }

            return;
        }

        if (status == GameStatus.MainMenu)
        {
            if (confirm)
            {
                StartRun();
            }
        }
        else if (status == GameStatus.Playing)
        {
            UpdatePlaying(elapsedMs, move);
        }
        else if (status == GameStatus.LevelComplete)
        {
            if (confirm)
            {
                AdvanceLevel();
            }
        }
        else if (status == GameStatus.Won)
        {
            if (confirm)
            {
                status = GameStatus.MainMenu;
            }
        }
        else if (status == GameStatus.Lost)
        {
            if (confirm)
            {
                StartRun();
            }
        }
    }

    public void Render(int windowWidth, int windowHeight)
    {
        renderer.RenderFrame(
            status,
            map,
            player,
            monsters,
            highScores,
            currentLevelIndex + 1,
            totalScore,
            windowWidth,
            windowHeight);
    }

    public Task WaitForPendingSaveAsync()
    {
        return pendingScoreSave;
    }


    private void UpdatePlaying(double elapsedMs, (int rowOffset, int colOffset)? move)
    {
        if (player == null || map == null)
        {

            return;
        }

        timeSinceLastMoveMs += elapsedMs;


        if (timeSinceLastMoveMs >= MoveIntervalMs && move != null)
        {
            player.RequestMove(move.Value.rowOffset, move.Value.colOffset);
            timeSinceLastMoveMs = 0;
        }

        player.Update(elapsedMs);

        foreach (var monster in monsters)
        {
            monster.Update(elapsedMs, player);
        }

        bool caught = false;
        foreach (var monster in monsters)
        {
            if (monster.IsAlive && monster.Row == player.Row && monster.Col == player.Col)
            {
                caught = true;
                break;
            }
        }

        if (caught)
        {
            status = GameStatus.Lost;
            return;
        }

        CollectKeyIfNeeded();
        CompleteLevelIfPossible();
    }


    private void CollectKeyIfNeeded()
    {
        if (player == null || map == null)
        {
            return;
        }

        if (player.HasKey)
        {

            return;
        }

        if (player.Row == map.KeyPosition.Row && player.Col == map.KeyPosition.Col)
        {
            player.CollectKey();

            map.Tiles[map.KeyPosition.Row, map.KeyPosition.Col] = TileType.Floor;
        }
    }

    private void CompleteLevelIfPossible()
    {
        if (player == null || map == null)
        {
            return;
        }

        if (!player.HasKey)
        {
            return;
        }

        if (player.Row != map.ExitPosition.Row || player.Col != map.ExitPosition.Col)
        {
            return;
        }

        totalScore += player.CalculateScore();
        levelsCompleted++;

        bool isLastLevel = currentLevelIndex >= LevelCatalogue.All.Count - 1;

        if (isLastLevel)
        {
            pendingScoreSave = SaveScoreAsync();
            status = GameStatus.Won;
        }
        else
        {
            status = GameStatus.LevelComplete;
        }
    }

    // resets everything and starts from level 1
    private void StartRun()
    {
        currentLevelIndex = 0;
        totalScore = 0;
        levelsCompleted = 0;
        LoadLevel(currentLevelIndex);
        status = GameStatus.Playing;
    }

    // moves on to the next level, or wins the game if there's nothing left
    private void AdvanceLevel()
    {
        currentLevelIndex++;

        if (currentLevelIndex >= LevelCatalogue.All.Count)
        {
            status = GameStatus.Won;
            return;
        }

        LoadLevel(currentLevelIndex);
        status = GameStatus.Playing;
    }

    // builds the map, player and monsters for the given level index
    private void LoadLevel(int index)
    {
        var definition = LevelCatalogue.All[index];
        var loadedMap = LevelCatalogue.LoadMap(index);

        map = loadedMap;
        player = new Player(loadedMap.PlayerSpawn.Row, loadedMap.PlayerSpawn.Col, loadedMap);
        monsters = new List<Monster>();

        var random = new Random();


        for (int i = 0; i < loadedMap.MonsterSpawns.Count; i++)
        {
            var spawn = loadedMap.MonsterSpawns[i];

            MonsterBehaviour behaviour;
            if (i == 0)
            {
                behaviour = MonsterBehaviour.Chase;
            }
            else if (i == 1)
            {
                behaviour = MonsterBehaviour.Patrol;
            }
            else
            {
                behaviour = MonsterBehaviour.Wander;
            }

            monsters.Add(new Monster(spawn.Row, spawn.Col, loadedMap, behaviour, definition.MonsterMoveIntervalMs, random));
        }

        timeSinceLastMoveMs = MoveIntervalMs;
    }


    private async Task SaveScoreAsync()
    {
        var entry = new ScoreEntry("Player", totalScore, levelsCompleted, DateTime.Now);

        try
        {
            await scoreService.SaveAsync(entry);
            highScores = await scoreService.LoadAsync();
        }
        catch (ScorePersistenceException)
        {

        }
    }
}
