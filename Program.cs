using TheAdventure.Game;
using TheAdventure.Game.Exceptions;

namespace TheAdventure;

public static class Program
{
    public static int Main()
    {
    
        try
        {
            using var game = GameApp.Create();
            game.Run();
            return 0;
        }
        catch (SdlException ex)
        {
            Console.Error.WriteLine($"SDL error in '{ex.Operation}': {ex.Message}");
            return 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Fatal: {ex}");
            return 2;
        }
    }
}
