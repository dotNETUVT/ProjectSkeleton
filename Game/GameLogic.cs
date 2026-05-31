using Silk.NET.Core;
using Snake.Input;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace Snake.Game;

public class GameLogic
{
    public GameState state { get; set; }
    private Random _random = new Random();

    // current move direction and position
    private int cCoord = 1;
    private int rCoord = 1;
    private int cMove = 1;
    private int rMove = 0;

    // move interval
    private double _moveInterval = 0.5;
    private double _moveTimer = 0;

    private int foodCount = 0;

    public GameLogic(int rows, int cols)
    {
        // initialize the game state
        state = new GameState(rows, cols);

        // add the snake
        state.Board[rCoord, cCoord] = state.Score + 3;

        // add the initial food
        AddFood();
    }

    public void Act(UserAction action)
    {
        switch (action)
        {
            case UserAction.Up:
                cMove = 0;
                rMove = -1;
                break;
            case UserAction.Down:
                cMove = 0;
                rMove = 1;
                break;
            case UserAction.Left:
                cMove = -1;
                rMove = 0;
                break;
            case UserAction.Right:
                cMove = 1;
                rMove = 0;
                break;
            default:
                break;
        }
    }

    public void Step(double time)
    {
        // if we're dead, do nothing
        if (state.IsDead) return;

        // check if it's time to move
        _moveTimer += time;
        if (_moveTimer >= _moveInterval)
        {
            // decrement the board
            AdjustBoard(-1);
            // move the snake
            MoveSnake();
            // add food if needed
            if (foodCount <= 0)
            {
                AddFood(2);
            }
            // keep the change
            // _moveTimer -= _moveInterval;
            // actually changed my mind, keeping the change means
            // that after a lagspike (such as resizing the window)
            // you may already be dead in a wall
            _moveTimer = 0;
        }
    }

    private void MoveSnake()
    {
        int rows = state.Board.GetLength(0);
        int cols = state.Board.GetLength(1);

        cCoord += cMove;
        rCoord += rMove;

        // check for border touch
        if (cCoord >= cols || rCoord >= rows || cCoord < 0 || rCoord < 0)
        {
            state.IsDead = true;
            return;
        }

        // check for self intersection
        if (state.Board[rCoord, cCoord] > 0)
        {
            state.IsDead = true;
            return;
        }

        // check for food consumed
        if (state.Board[rCoord, cCoord] == -1)
        {
            AdjustBoard(1);
            state.Score++;
            foodCount--;
        }

        state.Board[rCoord, cCoord] = state.Score + 3;
    }

    private void AdjustBoard(int change)
    {
        int rows = state.Board.GetLength(0);
        int cols = state.Board.GetLength(1);

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (state.Board[row, col] > 0)
                {
                    state.Board[row, col] += change;
                }
            }
        }
    }

    private void AddFood(int amount = 2)
    {
        int rows = state.Board.GetLength(0);
        int cols = state.Board.GetLength(1);

        // add the amount of food needed
        for (int i = 0; i < amount; i++)
        {
            // get a random coordinate
            int rc = _random.Next(0, cols);
            int rr = _random.Next(0, rows);

            // ensure there is nothing already there
            while (state.Board[rr, rc] != 0)
            {
                rc = _random.Next(0, cols);
                rr = _random.Next(0, rows);
            }

            // set it to food
            state.Board[rr, rc] = -1;
        }

        foodCount = amount;
    }
}
