// AI-generated
using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueGame.Core;

public class GameEngine
{
    private readonly TileType[,] _map;
    private readonly int _width;
    private readonly int _height;
    private readonly Player _player;
    private readonly List<Monster> _monsters;
    private readonly SaveManager _saveManager;
    
    public bool IsRunning { get; private set; } = true;
    public int HighScore { get; private set; }

    public GameEngine(int width, int height)
    {
        _width = width;
        _height = height;
        _map = new TileType[width, height];
        _monsters = new List<Monster>();
        _saveManager = new SaveManager();
        
        HighScore = _saveManager.LoadHighScore();
        _player = new Player("Hero", 2, 2, 100);

        GenerateMap();
    }

    private void GenerateMap()
    {
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                if (x == 0 || x == _width - 1 || y == 0 || y == _height - 1)
                    _map[x, y] = TileType.Wall;
                else
                    _map[x, y] = TileType.Floor;
            }
        }

        _map[_width - 2, _height - 2] = TileType.Exit;

        _monsters.Add(new Monster("Goblin", 5, 5, 'G', ConsoleColor.Red, 20, 5));
        _monsters.Add(new Monster("Orc", 10, 8, 'O', ConsoleColor.DarkRed, 45, 12));
    }

    public void Run()
    {
        Console.CursorVisible = false;
        
        while (IsRunning)
        {
            Render();
            HandleInput();
            UpdateGame();
        }

        EndGame();
    }

    private void Render()
    {
        Console.SetCursorPosition(0, 0);
        
        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                IEntity? entity = (x == _player.X && y == _player.Y) 
                    ? _player 
                    : _monsters.FirstOrDefault(m => m.X == x && m.Y == y && !m.IsDead);

                if (entity != null)
                {
                    Console.ForegroundColor = entity.Color;
                    Console.Write(entity.Symbol);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write(_map[x, y] switch
                    {
                        TileType.Wall => '#',
                        TileType.Exit => 'E',
                        _ => '.'
                    });
                }
            }
            Console.WriteLine();
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\nHP: {_player.Health}/{_player.MaxHealth} | Score: {_player.Score} | High Score: {HighScore}");
        Console.WriteLine("Controls: WASD to Move/Attack | Q to Quit");
    }

    private void HandleInput()
    {
        if (!Console.KeyAvailable) return;

        var key = Console.ReadKey(true).Key;
        int dx = 0, dy = 0;

        (dx, dy) = key switch
        {
            ConsoleKey.W => (0, -1),
            ConsoleKey.S => (0, 1),
            ConsoleKey.A => (-1, 0),
            ConsoleKey.D => (1, 0),
            ConsoleKey.Q => (0, 0),
            _ => (0, 0)
        };

        if (key == ConsoleKey.Q)
        {
            IsRunning = false;
            return;
        }

        if (dx != 0 || dy != 0)
        {
            MoveOrAttack(dx, dy);
        }
    }

    private void MoveOrAttack(int dx, int dy)
    {
        int targetX = _player.X + dx;
        int targetY = _player.Y + dy;

        var targetMonster = _monsters.FirstOrDefault(m => m.X == targetX && m.Y == targetY && !m.IsDead);

        if (targetMonster != null)
        {
            targetMonster.TakeDamage(15);
            if (targetMonster.IsDead)
            {
                _player.Score += 20;
            }
        }
        else if (_map[targetX, targetY] != TileType.Wall)
        {
            _player.X = targetX;
            _player.Y = targetY;
        }
    }

    private void UpdateGame()
    {
        if (_player.IsDead)
        {
            IsRunning = false;
        }

        if (_map[_player.X, _player.Y] == TileType.Exit)
        {
            _player.Score += 100;
            IsRunning = false;
        }
    }

    private void EndGame()
    {
        Console.Clear();
        _saveManager.SaveHighScore(_player.Score);
        _saveManager.Dispose();

        if (_player.IsDead)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("GAME OVER! You were slain by monsters.");
        }
        else if (_map[_player.X, _player.Y] == TileType.Exit)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("VICTORY! You escaped the shadow dungeon!");
        }
        else
        {
            Console.WriteLine("Game closed successfully.");
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Final Score: {_player.Score}");
        Console.WriteLine($"High Score: {_saveManager.LoadHighScore()}");
    }
}
// end AI-generated
