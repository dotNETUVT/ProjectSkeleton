using System;
using RogueGame.Core;

namespace ProjectSkeleton;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Welcome to Shadow Rogue!");
        Console.WriteLine("Press any key to enter the dungeon...");
        Console.ReadKey(true);

        GameEngine engine = new GameEngine(20, 12);
        engine.Run();
    }
}
