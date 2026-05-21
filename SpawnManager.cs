using System;
using System.Collections.Generic; 

namespace NutriQuest;

public class SpawnManager
{
    // AI-generated
    private int _goodFoodSpawnTimer = 0;
    private int _badFoodSpawnTimer = 0;
    private Random _random = new Random();

    public void Update(List<Collectible> goodFoods, List<Enemy> badFoods, Player player, int currentRoom)
    {
        // Good Food Spawning
        _goodFoodSpawnTimer++;
        if (_goodFoodSpawnTimer > GameSettings.GoodFoodSpawnRate)
        {
            int spawnX = _random.Next(GameSettings.SpawnMargin, GameSettings.ScreenWidth - GameSettings.SpawnMargin);
            int spawnY = _random.Next(GameSettings.SpawnMargin, GameSettings.ScreenHeight - GameSettings.SpawnMargin);
            goodFoods.Add(new Collectible(spawnX, spawnY, 20));
            _goodFoodSpawnTimer = 0;
        }

        // Bad Food Spawning
        _badFoodSpawnTimer++;
        int currentBadFoodRate = Math.Max(30, GameSettings.BadFoodSpawnRate - ((currentRoom - 1) * 30));

        if (_badFoodSpawnTimer > currentBadFoodRate)
        {
            int spawnX, spawnY;
            do
            {
                spawnX = _random.Next(GameSettings.SpawnMargin, GameSettings.ScreenWidth - GameSettings.SpawnMargin);
                spawnY = _random.Next(GameSettings.SpawnMargin, GameSettings.ScreenHeight - GameSettings.SpawnMargin);
            } 
            while (Math.Abs(spawnX - player.X) < 100 && Math.Abs(spawnY - player.Y) < 100);

            badFoods.Add(new Enemy(spawnX, spawnY, 60));
            _badFoodSpawnTimer = 0;
        }
    }
    // end AI-generated
}