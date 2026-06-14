using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace TheAdventure;

public enum Difficulty
{
    Easy,
    Medium,
    Difficult
}
public class MinesweeperBoard
    {
    public int Rows { get; }
    public int Columns { get; }
    public int TotalMines { get; }
    public int CellSize { get; }

    private readonly Cell[,] _grid;
    public bool GameOver { get; private set; } = false;
    public bool GameWon { get; private set; } = false;
    //esto lo pongo asi para que en en el primer click no haya una mina y ponga las minas teniendo en cuenta la casilla que he clickado
    private bool _firstClick = true;


    public MinesweeperBoard(Difficulty difficulty)
    {
        switch(difficulty)
        {
            case Difficulty.Easy:
                Rows = 9;
                Columns = 9;
                TotalMines = 10;
                CellSize = 88; 
                break;

            case Difficulty.Medium:
                Rows = 16;
                Columns = 16;
                TotalMines = 40;
                CellSize = 50;
                break;

            case Difficulty.Difficult:
                Rows = 20;
                Columns = 20;
                TotalMines = 80;
                CellSize = 40;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(difficulty));
        }

        _grid = new Cell[Rows, Columns];
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                _grid[r, c] = new Cell();
            }
        }
    }

    public Cell GetCell(int row, int col) => _grid[row, col];

    private void InitializeBoard(int startRow, int startCol)
    {
        //Ai helped because i didn´t know the sintaxis to use random function
        var random = new Random();
        int minesPlaced = 0;

        while(minesPlaced < TotalMines) 
        {
            int r = random.Next(Rows);
            int c = random.Next(Columns);

            // Ahora comprobamos que la mina no caiga en el primer clic NI en sus 8 casillas vecinas
            if (Math.Abs(r - startRow) <= 1 && Math.Abs(c - startCol) <= 1)
            {
                continue; // Si cae en la zona protegida, saltamos y buscamos otra posición
            }

            if (!_grid[r, c].IsMine)
            {
                _grid[r, c].IsMine = true;
                minesPlaced++;
            }
        }

        for (int r = 0; r<Rows; r++)
        {
            for (int c = 0; c<Columns; c++)
            {
                if (_grid[r, c].IsMine) continue;

                int nearMines = 0;
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int nr = r + dr;
                        int nc = c + dc;
                        if (nr >= 0 && nr<Rows && nc >= 0 && nc<Columns && _grid[nr, nc].IsMine)
                        {
                            nearMines++;
                        }
                    }
                }
                _grid[r, c].NearMines = nearMines;        
            }
        }
    } 


    public void RevealCell (int row, int col)
        {
            if (GameOver || GameWon || row < 0 || row >= Rows || col < 0 || col >= Columns) return;

            Cell cell = _grid[row, col];
            if (cell.IsRevealed || cell.HasFlag) return;    

            if (_firstClick)
            {
                _firstClick = false;
                InitializeBoard(row, col);


            }

            cell.IsRevealed = true;

            if(cell.IsMine)
            {
                GameOver = true;
                RevealAllMines();
                return;
            }
            //AI GENERATED. Porque no se me ocurria la logica de si no hay minas cercanas

            if (cell.NearMines == 0)
            {
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0)
                            continue;

                        RevealCell(row + dr, col + dc);
                    }
                }
            }
            CheckWinCondition();
    }

    public void PutFlag(int row, int col)
    {
        if (GameOver || GameWon || row < 0 || row >= Rows || col < 0 || col >= Columns) return;
        Cell cell = _grid[row, col];
        if (!cell.IsRevealed)
        {
            cell.HasFlag =!cell.HasFlag;
        }  
    }

    private void RevealAllMines()
    {
        foreach (var cell in _grid)
        {
            if (cell.IsMine)
            {
                cell.IsRevealed = true;
            }
        }
    }

    private void CheckWinCondition()
    {
        int hiddenSafeCells = 0;
        foreach (var cell in _grid)
        {
            if (!cell.IsMine && !cell.IsRevealed)
            {
                hiddenSafeCells++;
            }
        }

        if (hiddenSafeCells == 0)
        {
            GameWon = true;
        }
    }
}

