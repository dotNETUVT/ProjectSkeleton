using System;
using System.IO;
using System.Linq;
using Silk.NET.SDL;

namespace TheAdventure;

public class ScoreSaveException : Exception
{
    public ScoreSaveException(string message, Exception inner) : base(message, inner) { }
}

public enum CellState
{
    Empty,
    X,
    O
}

public unsafe class TicTacToeGame
{
    private CellState[] _board;
    private CellState _currentPlayer;
    private bool _gameOver;
    private bool _isDraw;
    private readonly string _scoreFile = "score.txt";

    public int XWins { get; private set; }
    public int OWins { get; private set; }
    public int Draws { get; private set; }

    public TicTacToeGame()
    {
        _board = new CellState[9];
        _currentPlayer = CellState.X;
        LoadScore();
    }

    public void HandleClick(int x, int y)
    {
        if (_gameOver)
        {
            ResetGame();
            return;
        }

        int col = x / 266;
        int row = y / 266;

        if (col < 0 || col > 2 || row < 0 || row > 2) return;

        int index = row * 3 + col;

        if (_board[index] == CellState.Empty)
        {
            _board[index] = _currentPlayer;

            if (CheckWin())
            {
                _gameOver = true;
                _isDraw = false;
                
                if (_currentPlayer == CellState.X) XWins++;
                if (_currentPlayer == CellState.O) OWins++;
                SaveScore();
            }
            else if (!_board.Any(c => c == CellState.Empty))
            {
                _gameOver = true;
                _isDraw = true;
                Draws++;
                SaveScore();
            }
            else
            {
                _currentPlayer = _currentPlayer switch
                {
                    CellState.X => CellState.O,
                    CellState.O => CellState.X,
                    _ => CellState.X
                };
            }
        }
    }

    private void ResetGame()
    {
        for (int i = 0; i < 9; i++)
        {
            _board[i] = CellState.Empty;
        }
        _gameOver = false;
        _isDraw = false;
        _currentPlayer = CellState.X;
    }

    private bool CheckWin()
    {
        int[,] winningLines = new int[,]
        {
            {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
            {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
            {0, 4, 8}, {2, 4, 6}
        };

        for (int i = 0; i < 8; i++)
        {
            if (_board[winningLines[i, 0]] == _currentPlayer &&
                _board[winningLines[i, 1]] == _currentPlayer &&
                _board[winningLines[i, 2]] == _currentPlayer)
            {
                return true;
            }
        }
        return false;
    }

    public void Render(Sdl sdl, Renderer* r)
    {
        if (_gameOver)
        {
            if (_isDraw)
                sdl.SetRenderDrawColor(r, 60, 60, 20, 255);
            else
                sdl.SetRenderDrawColor(r, 20, 60, 20, 255);
        }
        else
        {
            sdl.SetRenderDrawColor(r, 20, 20, 20, 255);
        }
        
        sdl.RenderClear(r);

        sdl.SetRenderDrawColor(r, 255, 255, 255, 255);
        sdl.RenderDrawLine(r, 266, 0, 266, 800);
        sdl.RenderDrawLine(r, 533, 0, 533, 800);
        sdl.RenderDrawLine(r, 0, 266, 800, 266);
        sdl.RenderDrawLine(r, 0, 533, 800, 533);

        for (int i = 0; i < 9; i++)
        {
            int col = i % 3;
            int row = i / 3;

            if (_board[i] == CellState.X)
            {
                DrawX(sdl, r, col, row);
            }
            else if (_board[i] == CellState.O)
            {
                DrawO(sdl, r, col, row);
            }
        }
    }

    private void DrawX(Sdl sdl, Renderer* r, int col, int row)
    {
        sdl.SetRenderDrawColor(r, 255, 50, 50, 255);
        int padding = 50;
        int x1 = col * 266 + padding;
        int y1 = row * 266 + padding;
        int x2 = (col + 1) * 266 - padding;
        int y2 = (row + 1) * 266 - padding;
        
        sdl.RenderDrawLine(r, x1, y1, x2, y2);
        sdl.RenderDrawLine(r, x2, y1, x1, y2);
    }

    private void DrawO(Sdl sdl, Renderer* r, int col, int row)
    {
        sdl.SetRenderDrawColor(r, 50, 150, 255, 255);
        int cx = col * 266 + 133;
        int cy = row * 266 + 133;
        int radius = 80;

        sdl.RenderDrawLine(r, cx, cy - radius, cx + radius, cy);
        sdl.RenderDrawLine(r, cx + radius, cy, cx, cy + radius);
        sdl.RenderDrawLine(r, cx, cy + radius, cx - radius, cy);
        sdl.RenderDrawLine(r, cx - radius, cy, cx, cy - radius);
    }

    private void LoadScore()
    {
        if (File.Exists(_scoreFile))
        {
            string[] lines = File.ReadAllLines(_scoreFile);
            if (lines.Length >= 3)
            {
                int.TryParse(lines[0].Split(':')[1], out int x);
                int.TryParse(lines[1].Split(':')[1], out int o);
                int.TryParse(lines[2].Split(':')[1], out int d);
                
                XWins = x;
                OWins = o;
                Draws = d;
            }
        }
    }

    private void SaveScore()
    {
        try
        {
            string[] content = new string[] 
            { 
                $"X:{XWins}", 
                $"O:{OWins}", 
                $"Draws:{Draws}" 
            };
            File.WriteAllLines(_scoreFile, content);
        }
        catch (Exception ex)
        {
            throw new ScoreSaveException("Failed to save the score file.", ex);
        }
    }
}