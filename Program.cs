using Silk.NET.SDL;

namespace TheAdventure;

internal static class Program
{
    private const int windowWidth = 1280;
    private const int windowHeight = 960;

    private static async Task Main(string[] args)
    {
        var repo = new ScoreRepository();
        (string playerName, int chips, int highScore) = await repo.LoadAsync();
        var game = new Blackjack(playerName, chips);
        game.HighScore = highScore;
        using var sdl = new SdlWrapper("Blackjack", windowWidth, windowHeight);
        var table = new TableRenderer(game);
        var hud = new HudRenderer(game);
        bool works = true;
        while (works)
        {
            while (sdl.PollEvents(out Event e))
            {
                if (e.Type == (uint)EventType.Quit)
                {
                    works = false;
                    break;
                }

                if (e.Type == (uint)EventType.Keydown)
                {
                    var scancode = (int)e.Key.Keysym.Scancode;
                    //Console.WriteLine($"Scancode: {scancode}");
                    var key = (KeyCode)scancode;
                    HandleInput(game, key, ref works);
                }
            }
            sdl.Clear(34, 100, 56);
            table.Render(sdl, windowWidth, windowHeight);
            hud.Render(sdl, windowWidth, windowHeight);
            sdl.Present();
        }
        await repo.SaveAsync(game.Player.Name, game.Player.Chips, game.HighScore);
    }

    private static void HandleInput(Blackjack game, KeyCode key, ref bool works)
    {
        switch (game.State)
        {
            case GameState.Betting:
                switch (key)
                {
                    case KeyCode.Up:
                        game.IncreaseBet(10);
                        break;
                    case KeyCode.Down:
                        game.DecreaseBet(10);
                        break;
                    case KeyCode.Return:
                        game.ConfirmBet();
                        break;
                    case KeyCode.Escape:
                        works = false;
                        break;
                }
                break;

            case GameState.PlayerTurn:
                switch (key)
                {
                    case KeyCode.H:
                        game.Hit();
                        break;
                    case KeyCode.S:
                        game.Stand();
                        break;
                    case KeyCode.D:
                        game.DoubleDown();
                        break;
                    case KeyCode.T:
                        game.Split();
                        break;
                }
                break;

            case GameState.Payout:
                if (key == KeyCode.Return)
                    game.NextRound();
                break;

            case GameState.GameOver:
                if (key == KeyCode.Escape)
                    works = false;
                break;
        }
    }
}