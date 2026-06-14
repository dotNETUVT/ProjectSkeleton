using System;
using System.Collections.Generic;
using System.Linq;

namespace TheAdventure;

public class SnakeGame
{
    private readonly Random _random = new();

    public Queue<(int X, int Y)> Body { get; } = new();
    public (int X, int Y) Food { get; private set; }

    public int Score { get; private set; }

    public bool IsGameOver { get; set; }
    public Direction CurrentDirection { get; set; } = Direction.Up;

    public SnakeGame()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        Body.Clear();
        // Tail to head ordering in the queue
        // (20, 22) is the tail, (20, 21) is middle, (20, 20) is head
        Body.Enqueue((20, 22));
        Body.Enqueue((20, 21));
        Body.Enqueue((20, 20));

        Score = 0;
        IsGameOver = false;
        CurrentDirection = Direction.Up;

        GenerateFood();
    }

    public void GenerateFood()
    {
        int x, y;
        do
        {
            x = _random.Next(0, Constants.GridWidth);

            y = _random.Next(0, Constants.GridHeight);
        } while (Body.Contains((x, y)));

        Food = (x, y);
    }

    public void Update()
    {
        if (IsGameOver) return;

        var head = Body.Last();

        (int X, int Y) newHead = CurrentDirection switch
        {
            Direction.Up => (head.X, head.Y - 1),
            Direction.Down => (head.X, head.Y + 1),
            Direction.Left => (head.X - 1, head.Y),
            Direction.Right => (head.X + 1, head.Y),
            _ => head
        };

        // Collision Check: Bounds
        if (newHead.X < 0 || newHead.X >= Constants.GridWidth ||
            newHead.Y < 0 || newHead.Y >= Constants.GridHeight)
        {
            IsGameOver = true;
            return;
        }

        // Collision Check: Self (LINQ body.Contains(newHead))
        if (Body.Contains(newHead))
        {
            IsGameOver = true;
            return;
        }

        // Grow or Go Logic
        if (newHead == Food)
        {
            Body.Enqueue(newHead);
            Score++;
            
            GenerateFood();
        }
        else
        {
            Body.Enqueue(newHead);
            Body.Dequeue();
        }
    }

    public void Reset()
    {
        InitializeGame();
    }
}