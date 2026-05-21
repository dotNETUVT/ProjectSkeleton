using Silk.NET.Maths;

namespace NutriQuest;

public static class LevelManager
{
    public static int CheckDoors(Player player, int score, int currentRoom, int maxRooms)
    {
        Rectangle<int> playerRect = player.GetBounds();

        // Right Door
        if (score >= currentRoom * 500 && currentRoom < maxRooms)
        {
            Rectangle<int> rightDoor = new Rectangle<int>(770, 350, 30, 100);
            if (Physics.CheckCollision(playerRect, rightDoor))
            {
                return 1; 
            }
        }

        // Left Door
        if (currentRoom > 1)
        {
            Rectangle<int> leftDoor = new Rectangle<int>(0, 350, 30, 100);
            if (Physics.CheckCollision(playerRect, leftDoor))
            {
                return -1;
            }
        }

        return 0;
    }
}