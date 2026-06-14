using Silk.NET.Maths;
using System;
using System.Collections.Generic;
using System.IO;
using TheAdventure.Models;
using System.Linq;
using TheAdventure.Score;

namespace TheAdventure.Models;

public class GameLogic
{

    public int Rows { get; } = 20;
    public int Columns { get; } = 20;
    public GridValue[,] Grid { get; }
    private readonly LinkedList<Position> _snakePositions;


    public bool IsGameOver { get; private set; } = false;
    public int Score { get; private set; } = 0;
    public int HighScore { get; private set; } = 0;

    public bool IsPaused { get; private set; } = false;

    private readonly IHighScoreRepository _highScoreRepository;

    private readonly Random _rand = new Random();


    public GameLogic(IHighScoreRepository highScoreRepository)
    {
        _highScoreRepository = highScoreRepository;

        _snakePositions = new LinkedList<Position>();
        Grid = new GridValue[Rows, Columns];

        HighScore = _highScoreRepository.Load();
        AddSnake();
        AddFood();
    }


    public void TogglePause()
    {
        if (!IsGameOver)
        {
           IsPaused = !IsPaused;
        }
    }


    public void AddSnake()
    {
        int row_start_snake = Rows / 2; 
        int columnPointSnakeStart = Columns / 2;

       
        _snakePositions.Clear();

      
        _snakePositions.AddFirst(new Position(row_start_snake, columnPointSnakeStart - 1));
        _snakePositions.AddFirst(new Position(row_start_snake, columnPointSnakeStart));
        _snakePositions.AddFirst(new Position(row_start_snake, columnPointSnakeStart + 1));

  
        Grid[row_start_snake, columnPointSnakeStart - 1] = GridValue.Snake;
        Grid[row_start_snake, columnPointSnakeStart] = GridValue.Snake;
        Grid[row_start_snake, columnPointSnakeStart + 1] = GridValue.Snake;
    }


    // AI-generated
    public bool IsPositionOccupiedBySnake(Position targetPosition)
    {
        if (_snakePositions == null || targetPosition == null) return false;

        
        return _snakePositions.Any(p => p != null && p.Row == targetPosition.Row && p.Col == targetPosition.Col);
    }
    // AI-generated

    public void AddFood()
    {
        int randomRow;
        int randomCol;

        
        Position potentialFoodPosition = new Position(0, 0);

        do
        {
            randomRow = _rand.Next(0, Rows);
            randomCol = _rand.Next(0, Columns);

            
            potentialFoodPosition = new Position(randomRow, randomCol);

            
        } while (Grid[randomRow, randomCol] != GridValue.Empty || IsPositionOccupiedBySnake(potentialFoodPosition));

        Grid[randomRow, randomCol] = GridValue.Food;
    }



    public void Move(Direction direction)
    {
        //Ai_generated
        Position currentHead = _snakePositions.First!.Value;
        //Ai_generated

        int newRow = currentHead.Row + direction.RowOffset;
        int newCol = currentHead.Col + direction.ColumnOffset;


        
        if (newRow >= Rows) newRow = 0;
        else if (newRow < 0) newRow = Rows - 1;


        if (newCol >= Columns) newCol = 0;
        else if (newCol < 0) newCol = Columns - 1;



        Position newHead = new Position(newRow, newCol);


        if (Grid[newHead.Row, newHead.Col] == GridValue.Snake)
        {
            IsGameOver = true;
            return;
        }



        if (Grid[newHead.Row, newHead.Col] == GridValue.Food)
        {
            _snakePositions.AddFirst(newHead);
            Grid[newHead.Row, newHead.Col] = GridValue.Snake;

            Score += 1; 

            if(Score > HighScore)
            {
                HighScore = Score;
                _highScoreRepository.Save(HighScore);
            }

            AddFood();
        }
        else
        {
            _snakePositions.AddFirst(newHead);
            Grid[newHead.Row, newHead.Col] = GridValue.Snake;

            //Ai_generated
            Position oldTail = _snakePositions.Last!.Value;
            //Ai_generated
            _snakePositions.RemoveLast();

            Grid[oldTail.Row, oldTail.Col] = GridValue.Empty;
        }




        
    }

  
    public Direction CurrentDirection { get; private set; } = Direction.Right;

    
    public void ChangeDirection(Direction newDirection)
    {
        if (newDirection == Direction.Up && CurrentDirection != Direction.Down)
            CurrentDirection = Direction.Up;

        else if (newDirection == Direction.Down && CurrentDirection != Direction.Up)
            CurrentDirection = Direction.Down;

        else if (newDirection == Direction.Left && CurrentDirection != Direction.Right)
            CurrentDirection = Direction.Left;

        else if (newDirection == Direction.Right && CurrentDirection != Direction.Left)
            CurrentDirection = Direction.Right;
    }

   
    public void ResetGame()
    {
   
        IsGameOver = false;

        
        CurrentDirection = Direction.Right;


        Score = 0;

       
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                Grid[r, c] = GridValue.Empty;
            }
        }

        _snakePositions.Clear();

      
        AddSnake();

        AddFood();
    }


}
 
