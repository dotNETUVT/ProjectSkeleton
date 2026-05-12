using ReapersBlackjack.Engine;
using ReapersBlackjack.Input;
using ReapersBlackjack.Persistence;
using ReapersBlackjack.Rendering;

namespace TheAdventure;

public static class Program
{
    public static async Task Main()
    {
        using var renderer = new ConsoleRenderer();
        var input = new ConsoleInput();
        var repo = new HighScoreRepository();

        var engine = new GameEngine(renderer, input, repo);
        await engine.RunAsync();
    }
}
