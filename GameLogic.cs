using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TheAdventure;

public class GameLogic
{
    public List<System.Drawing.Point> SnakeBody { get; private set; } = new();
    public System.Drawing.Point FoodPosition { get; private set; }
    public System.Drawing.Point CurrentDirection { get; set; }
    
    public int GridSize => 20; 
    public int GridWidth => 40; 
    public int GridHeight => 40;
    
    public int Score { get; private set; }
    public int BestScore { get; private set; }

    public GameState CurrentState {get; private set; } = GameState.Playing; 

    public bool GameOver => CurrentState == GameState.GameOver || CurrentState == GameState.Victory; 
                                            
    private Random random = new();
    private const string HighScoreFile = "highscore.txt";

    public GameLogic()
    {
        LoadHighScore();        
        RestartGame();
    }

    private void LoadHighScore()
    {
        if (File.Exists(HighScoreFile))
        {
            try
            {
                string content = File.ReadAllText(HighScoreFile);
                if (int.TryParse(content, out int savedScore))
                {
                    BestScore = savedScore;
                }
            }
            catch (Exception)
            {
                BestScore = 0;
            }
        }
        else
        {
            BestScore = 0;
        }
    }    

    public void RestartGame()
    {
        SnakeBody.Clear();
        SnakeBody.Add(new System.Drawing.Point(20, 20)); 
        SnakeBody.Add(new System.Drawing.Point(19, 20));
        SnakeBody.Add(new System.Drawing.Point(18, 20));
        
        CurrentDirection = new System.Drawing.Point(1, 0); 
        
        Score = 0;
        CurrentState = GameState.Playing; 
        SpawnFood();
    }

    public void SpawnFood()
    {
        if (SnakeBody.Count >= (GridWidth*GridHeight) - 1) return; 

        int x, y; 
        System.Drawing.Point newPosition; 
        System.Drawing.Point lastMeal = FoodPosition;

        do
        {
            x = random.Next(0, GridWidth);
            y = random.Next(0, GridHeight);
            newPosition = new System.Drawing.Point(x, y);

        } while (SnakeBody.Any(segment => segment == newPosition) || newPosition == lastMeal); 

        FoodPosition = newPosition; 
    }

    public void UpdateGame()
    {
        if (CurrentState != GameState.Playing) return;

        System.Drawing.Point currentHeadPosition = SnakeBody[0];
        System.Drawing.Point newHeadPosition = new System.Drawing.Point(
            currentHeadPosition.X + CurrentDirection.X, currentHeadPosition.Y + CurrentDirection.Y);

        if (newHeadPosition.X < 0 || newHeadPosition.X > GridWidth - 1 
        || newHeadPosition.Y < 0 || newHeadPosition.Y > GridHeight - 1)
        {
            EndGame(GameState.GameOver);
            return;
        }

        if (SnakeBody.Any(segment => segment == newHeadPosition))
        {
            EndGame(GameState.GameOver);
            return; 
        }

        SnakeBody.Insert(0, newHeadPosition);

        if (newHeadPosition == FoodPosition)
        {
            Score += 1;

            if (SnakeBody.Count >= GridWidth * GridHeight)
            {
                EndGame(GameState.Victory);
                return;
            }
            
            SpawnFood();
        }
        else
        {
            SnakeBody.RemoveAt(SnakeBody.Count - 1);
        }
    }

    private void EndGame(GameState finalState)
    {
        CurrentState = finalState; 

        if (Score > BestScore)
        {
            BestScore = Score; 
            try
            {
                File.WriteAllText(HighScoreFile, BestScore.ToString());
            }
            catch (Exception)
            {}
        }
    }
}