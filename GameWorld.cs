using System;
using System.Collections.Generic;
using Silk.NET.Maths;

namespace NutriQuest;

public enum GameState
{
    MainMenu,
    Playing,
    GameOver,
    GameWon
}

public class GameWorld
{
    public Player Player { get; private set; }
    public List<Collectible> GoodFoods { get; private set; }
    public List<Enemy> BadFoods { get; private set; }
    public List<Projectile> Projectiles { get; private set; }
    
    public int Score { get; internal set; }
    public int HighScore { get; private set; } 
    private const string SaveFile = "highscore.txt"; 
    public int CurrentRoom { get; private set; } = 1;
    public int MaxRooms { get; private set; } = 3;

    public IWeapon CurrentWeapon { get; private set; } = new RangedWeapon();
    public Rectangle<int>? ActiveMeleeBox { get; internal set; }
    public int MeleeTimer { get; internal set; } = 0;
    private SpawnManager _spawnManager;

    internal int _lastMilestone = 0;

    public Boss? FinalBoss { get; private set; }

    public GameState State { get; private set; } = GameState.MainMenu;
    public string EndMessage { get; private set; } = "";

    public GameWorld()
    {
        Player = new Player(GameSettings.ScreenWidth / 2, GameSettings.ScreenHeight / 2);
        GoodFoods = new List<Collectible>();
        BadFoods = new List<Enemy>();
        Projectiles = new List<Projectile>();
        _spawnManager = new SpawnManager();

        if (System.IO.File.Exists(SaveFile))
        {
            if (int.TryParse(System.IO.File.ReadAllText(SaveFile), out int savedScore))
            {
                HighScore = savedScore;
            }
        }
    }

    public void StartGame()
    {
        AudioManager.PlayBgm("assets/background.wav");
        Score = 0;
        CurrentRoom = 1;
        Player = new Player(GameSettings.ScreenWidth / 2, GameSettings.ScreenHeight / 2);
        GoodFoods.Clear();
        BadFoods.Clear();
        Projectiles.Clear();
        FinalBoss = null;
        State = GameState.Playing;
        Console.WriteLine("Game Started!");
    }

    public void GoToMainMenu()
    {
        State = GameState.MainMenu;
    }

    private void CheckAndSaveHighScore()
    {
        if (Score > HighScore)
        {
            HighScore = Score;
            System.IO.File.WriteAllText(SaveFile, HighScore.ToString());
            Console.WriteLine($"NEW HIGH SCORE SAVED: {HighScore}");
        }
    }

    public void TriggerGameOver()
    {
        AudioManager.PlaySfx("assets/Loss.wav");
        CheckAndSaveHighScore();
        State = GameState.GameOver;
        Console.WriteLine("\n*** GAME OVER ***\nTry eating more broccoli next time.");
    }

    public async void TriggerWin()
    {
        CheckAndSaveHighScore();
        State = GameState.GameWon;
        Console.WriteLine("\n*** YOU WIN! Fetching your reward... ***");
        
        // Fetch API joke (kind of hard to implement into the game, so we'll just print it in the console to not overcomplicate this)
        AudioManager.PlaySfx("assets/Win.mp3");
        EndMessage = await JokeFetcher.GetJokeAsync();
        Console.WriteLine($"\nCHUCK NORRIS FACT:\n{EndMessage}\n");
    }

    public void HandleInput(ReadOnlySpan<byte> keyboardState)
    {
        if (State != GameState.Playing) return;
        Player.HandleInput(keyboardState);
    }
    
    internal void ChangeRoom(int newRoom, bool wentRight)
    {
        CurrentRoom = newRoom;
        BadFoods.Clear();
        GoodFoods.Clear();
        Projectiles.Clear();
        AudioManager.PlaySfx("assets/Door.mp3");

        // Spawn Boss if Room 3
        if (CurrentRoom == 3)
        {
            FinalBoss = new Boss(GameSettings.ScreenWidth / 2 - 75, GameSettings.ScreenHeight / 2 - 75);
        }
        else
        {
            FinalBoss = null;
        }

        if (wentRight)
            Player.SetPosition(50, GameSettings.ScreenHeight / 2 - Player.Size / 2);
        else
            Player.SetPosition(GameSettings.ScreenWidth - 80, GameSettings.ScreenHeight / 2 - Player.Size / 2);

        Console.WriteLine($"\n--- ENTERED ROOM {CurrentRoom} ---");
    }

    public void ToggleWeapon()
    {
        if (CurrentWeapon is RangedWeapon)
            CurrentWeapon = new MeleeWeapon();
        else
            CurrentWeapon = new RangedWeapon();
            
        Console.WriteLine($"Switched weapon to: {CurrentWeapon.GetType().Name}");
    }

    public void HandleMouseClick(int targetX, int targetY)
    {
        if (State != GameState.Playing) return;
        
        Rectangle<int>? tempBox = ActiveMeleeBox;
        int tempTimer = MeleeTimer;

        CurrentWeapon.Attack(Player, targetX, targetY, Projectiles, ref tempBox, ref tempTimer); 
        
        if (tempTimer == 15 && MeleeTimer == 0 && tempBox.HasValue)
        {
            Score += CollisionManager.HandleInstantMelee(tempBox.Value, BadFoods, FinalBoss, out bool bossDefeated);
            if (bossDefeated)
            {
                TriggerWin();
                return;
            }
        }

        ActiveMeleeBox = tempBox;
        MeleeTimer = tempTimer;
    }

public void Update()
    {
        if (State != GameState.Playing) return;

        _spawnManager.Update(GoodFoods, BadFoods, Player, CurrentRoom);

        foreach (var badFood in BadFoods) 
        {
            badFood.Update(Player);
        }
        if (FinalBoss != null && !FinalBoss.IsDefeated)
        {
            FinalBoss.Update(Player, BadFoods);
        }

        Score += CollisionManager.HandleProjectiles(Projectiles, BadFoods, FinalBoss, out bool bossDefeated);
        if (bossDefeated)
        {
            Console.WriteLine("\nCONGRATS! You've defeated the Boss and won the game!");
            TriggerWin();
            return;
        }

        // Melee Attack Timer
        if (MeleeTimer > 0)
        {
            MeleeTimer--;
            if (MeleeTimer <= 0) ActiveMeleeBox = null;
        }

        // Player Collisions
        Score += CollisionManager.HandlePlayerCollisions(Player, GoodFoods, BadFoods, FinalBoss, out bool playerDied);
        if (playerDied)
        {
            TriggerGameOver();
            return;
        }

        // Score Milestone Check
        if (Score >= _lastMilestone + 100)
        {
            _lastMilestone += 100;
            Console.WriteLine($"\n--- MILESTONE REACHED: {_lastMilestone} POINTS! ---");
        }

        int roomChange = LevelManager.CheckDoors(Player, Score, CurrentRoom, MaxRooms);
        if (roomChange == 1)
        {
            ChangeRoom(CurrentRoom + 1, wentRight: true);
        }
        else if (roomChange == -1)
        {
            ChangeRoom(CurrentRoom - 1, wentRight: false);
        }
    }

}