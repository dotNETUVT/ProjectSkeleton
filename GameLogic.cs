using System;
using System.Collections.Generic;
using System.IO;

namespace NeonRider;

public enum GameState
{
    StartScreen,
    Playing,
    GameOver
}

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class GameLogic
{
    private AudioEngine _audio;
    private double _scrollOffset = 0;
    private double _playerX = 0;
    private double _steerSpeed = 1500.0;
    private DateTimeOffset _lastUpdate = DateTimeOffset.Now;
    private const string SaveFilePath = "highscore.txt";
    private double _menuCooldown = 0;
    public const double RoadWidth = 2000.0;
    public double _speed;
    public double DistanceTraveled { get; private set; } = 0;
    public double HighScore { get; private set; } = 0; 
    public GameState CurrentState { get; private set; } = GameState.StartScreen;
    public List<GameObject> Obstacles { get; private set; } = new List<GameObject>();
    public string BikeState { get; private set; } = "Center";

    // Spawn rng and frequency
    private Random _random = new Random();
    private double _timeSinceLastSpawn = 0;

    // Difficulty related
    public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Medium;
    private double _coinValue = 0;
    private double _spawnFrequency = 0;
    private double _baseSpeed = 60;

    public double ScrollOffset => _scrollOffset;
    public double PlayerX => _playerX;

    public GameLogic(AudioEngine audio)
    {
        _audio = audio;

        // Load high-score
        if (File.Exists(SaveFilePath))
        {
            string savedData = File.ReadAllText(SaveFilePath);
            if (double.TryParse(savedData, out double parsedScore))
            {
                HighScore = parsedScore;
            }
        }
    }

    public void ProcessFrame(InputLogic input)
    {
        var currentTime = DateTimeOffset.Now;
        var msSinceLastFrame = (currentTime - _lastUpdate).TotalMilliseconds;
        _lastUpdate = currentTime;

        // ==================
        // Start screen logic
        // ==================

        if (CurrentState == GameState.StartScreen)
        {
            _scrollOffset = (_scrollOffset + (_baseSpeed * (msSinceLastFrame / 1000.0))) % 10.0;

            // Prevents the menu from flying too fast when you hold a key
            _menuCooldown -= msSinceLastFrame;

            if (_menuCooldown <= 0)
            {
                if (input.IsUpPressed && SelectedDifficulty > Difficulty.Easy)
                {
                    SelectedDifficulty--;
                    _menuCooldown = 150;
                }
                else if (input.IsDownPressed && SelectedDifficulty < Difficulty.Hard)
                {
                    SelectedDifficulty++;
                    _menuCooldown = 150;
                }
            }

            if (input.IsEnterPressed)
            {
                // Inreased coin value to reward high difficulty and increase score
                switch (SelectedDifficulty)
                {
                    case Difficulty.Easy:
                        _baseSpeed = 60;
                        _spawnFrequency = 500;
                        _coinValue = 500;
                        break;
                    case Difficulty.Medium:
                        _baseSpeed = 80;
                        _spawnFrequency = 300;
                        _coinValue = 1000;
                        break;
                    case Difficulty.Hard:
                        _baseSpeed = 100;
                        _spawnFrequency = 200;
                        _coinValue = 2000;
                        break;
                }
                _speed = _baseSpeed;

                CurrentState = GameState.Playing;

                _audio.PlayMusic("assets/music.mp3");
            }

            return;
        }

        if (CurrentState == GameState.GameOver)
        {
            return;
        }

        // ==========
        // Game logic
        // ==========

        // 1. Move the road, accelerate bike
        double distanceThisFrame = _speed * (msSinceLastFrame / 1000.0);
        _scrollOffset = (_scrollOffset + (distanceThisFrame)) % 10.0;

        DistanceTraveled += distanceThisFrame;

        _speed += 0.5 * (msSinceLastFrame / 1000.0);

        // 2. Steer the Bike
        if (input.IsTurningLeft)
        {
            _playerX -= _steerSpeed * (msSinceLastFrame / 1000.0);
            BikeState = "Left";
        }
        else if (input.IsTurningRight)
        {
            _playerX += _steerSpeed * (msSinceLastFrame / 1000.0);
            BikeState = "Right";
        }
        else
        {
            BikeState = "Center";
        }

        double maxBoundary = RoadWidth * 0.9;
        _playerX = Math.Clamp(_playerX, -maxBoundary, maxBoundary);

        // 3. Spawn trees and coins
        _timeSinceLastSpawn += msSinceLastFrame;
        if (_timeSinceLastSpawn > _spawnFrequency)
        {
            // Spawn at Z=2000 (horizon). Random lane from -0.8 (left) to 0.8 (right)
            double randomLane = (_random.NextDouble() * 1.6) - 0.8;

            if (_random.NextDouble() > 0.3)
            {
                Obstacles.Add(new Obstacle(2000.0, randomLane));
            }
            else
            {
                Obstacles.Add(new Collectible(2000.0, randomLane));
            }

            _timeSinceLastSpawn = 0;
        }

        // 4. Lifecycle 
        foreach (var obs in Obstacles)
        {
            obs.Z -= _speed * 10.0 * (msSinceLastFrame / 1000.0);

            // Check z axis first (how "far" the object is)
            if (obs.Z < 20 && obs.Z > 1.0)
            {
                double obstaclePixelX = obs.LaneOffset * RoadWidth;

                // Check x axis next (how wide it is)
                if (Math.Abs(_playerX - obstaclePixelX) < obs.HitboxRadius)
                {
                    if (obs is Obstacle tree)
                    {
                        CurrentState = GameState.GameOver;

                        _audio.PlaySound("assets/crash.mp3");
                        _audio.StopMusic();

                        if (DistanceTraveled > HighScore)
                        {
                            HighScore = DistanceTraveled;

                            File.WriteAllText(SaveFilePath, HighScore.ToString("F0"));
                        }
                    }
                    else if (obs is Collectible coin)
                    {
                        DistanceTraveled += _coinValue;
                        coin.IsAlive = false; // Remove coin to avoid collecting it multiple times

                        _audio.PlaySound("assets/coin.mp3");
                    }
                }

            }

            if (obs.Z < 1.0)
            {
                obs.IsAlive = false;
            }
        }

        Obstacles.RemoveAll(o => !o.IsAlive);
    }

    public void Reset()
    {
        _scrollOffset = 0;
        _playerX = 0;
        _timeSinceLastSpawn = 0;
        Obstacles.Clear(); 
        CurrentState = GameState.Playing;

        DistanceTraveled = 0;
        _speed = _baseSpeed;
        _lastUpdate = DateTimeOffset.Now;
        _audio.PlayMusic("assets/music.mp3");
    }
}