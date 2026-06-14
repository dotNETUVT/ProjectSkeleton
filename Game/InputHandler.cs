namespace HarvestRush.Game;

public sealed class InputHandler
{
    public void HandleKeyDown(GameState game, KeyCode key)
    {
        if (key == KeyCode.Escape)
        {
            game.RequestQuit();
            return;
        }

        if (game.Phase == GamePhase.Playing)
        {
            HandlePlaying(game, key);
        }
        else if (key == KeyCode.Return)
        {
            // On the Start and Game Over screens, Enter starts / restarts the round.
            game.StartRound();
        }
    }

    public void HandleMouseDown(GameState game, MouseButton button)
    {
        if (button == MouseButton.Primary && game.Phase == GamePhase.Playing)
        {
            game.Interact();
        }
    }

    private static void HandlePlaying(GameState game, KeyCode key)
    {
        if (key == KeyCode.One)
        {
            game.SelectTool(0);
        }
        else if (key == KeyCode.Two)
        {
            game.SelectTool(1);
        }
        else if (key == KeyCode.Three)
        {
            game.SelectTool(2);
        }
        else if (key == KeyCode.Space)
        {
            game.Interact();
        }
    }
}
