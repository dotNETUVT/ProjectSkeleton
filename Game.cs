using System;
using System.Collections.Generic;
using System.Linq;

namespace TheAdventure;

public sealed class Game
{
    private readonly Position playerStart = new(1, 1);
    private readonly Position firstEnemyStart = new(12, 1);
    private readonly Position secondEnemyStart = new(10, 6);

    private TimeSpan enemyTimer = TimeSpan.Zero;

    public Game()
    {
        Map = GameMap.CreateDefault();
        Player = new Player(playerStart);

        Coins =
        [
            new Coin(new Position(3, 1)),
            new Coin(new Position(7, 1)),
            new Coin(new Position(13, 2)),
            new Coin(new Position(2, 4)),
            new Coin(new Position(6, 6)),
            new Coin(new Position(14, 6))
        ];

        Enemies =
        [
            new Enemy(
                firstEnemyStart,
                [
                    Direction.Left,
                    Direction.Left,
                    Direction.Right,
                    Direction.Right
                ]),
            new Enemy(
                secondEnemyStart,
                [
                    Direction.Up,
                    Direction.Down,
                    Direction.Left,
                    Direction.Right
                ])
        ];
    }

    public GameMap Map { get; }

    public Player Player { get; }

    public List<Coin> Coins { get; }

    public List<Enemy> Enemies { get; }

    public GameState State { get; private set; } = GameState.Playing;

    public int Score { get; private set; }

    public int RemainingCoins => Coins.Count(coin => !coin.IsCollected);

    public void MovePlayer(Direction direction)
    {
        if (State != GameState.Playing)
        {
            return;
        }

        Player.Move(direction, Map);
        CollectCoins();
        CheckWinCondition();
        CheckEnemyCollision();
    }

    public void Update(TimeSpan elapsed)
    {
        if (State != GameState.Playing)
        {
            return;
        }

        enemyTimer += elapsed;

        if (enemyTimer < TimeSpan.FromMilliseconds(900))
        {
            return;
        }

        enemyTimer = TimeSpan.Zero;

        foreach (var enemy in Enemies)
        {
            enemy.Update(Map);
        }

        CheckEnemyCollision();
    }

    public void Reset()
    {
        Player.Reset(playerStart);

        Coins.Clear();
        Coins.AddRange(
        [
            new Coin(new Position(3, 1)),
            new Coin(new Position(7, 1)),
            new Coin(new Position(13, 2)),
            new Coin(new Position(2, 4)),
            new Coin(new Position(6, 6)),
            new Coin(new Position(14, 6))
        ]);

        Enemies[0].Reset(firstEnemyStart);
        Enemies[1].Reset(secondEnemyStart);

        Score = 0;
        enemyTimer = TimeSpan.Zero;
        State = GameState.Playing;
    }

    private void CollectCoins()
    {
        foreach (var coin in Coins.Where(coin => !coin.IsCollected && coin.Position == Player.Position))
        {
            coin.Collect();
            Score += 10;
        }
    }

    private void CheckEnemyCollision()
    {
        if (Enemies.Any(enemy => enemy.Position == Player.Position))
        {
            State = GameState.Lost;
        }
    }

    private void CheckWinCondition()
    {
        if (RemainingCoins == 0)
        {
            State = GameState.Won;
        }
    }
}