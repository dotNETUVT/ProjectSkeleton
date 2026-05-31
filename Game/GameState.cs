using System;
using System.Collections.Generic;
using System.Text;

namespace Snake.Game;

public class GameState
{
    public int[,] Board { get; set; }
    public bool IsDead { get; set; }
    public int Score { get; set; }

    public GameState(int rows, int cols)
    {
        this.Board = new int[rows, cols];
        this.IsDead = false;
        this.Score = 0;
    }
}