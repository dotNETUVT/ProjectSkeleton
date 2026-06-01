namespace TheAdventure;

public sealed class HudRenderer: IRenderable
{
    private readonly Blackjack _game;

    public HudRenderer(Blackjack game)
    {
        _game = game;
    }

    public void Render(SdlWrapper wrapper, int windowWidth, int windowHeight)
    {
        int hudY = windowHeight - 100;
        wrapper.FillRect(0, hudY, windowWidth, 100, 20, 60, 30);
        PixelText.RenderText(wrapper, "CHIPS", 20, hudY + 10, 180, 180, 180);
        PixelText.RenderText(wrapper, _game.Player.Chips.ToString(), 20, hudY + 30, 255, 200, 50);
        PixelText.RenderText(wrapper, "BET", 150, hudY + 10, 180, 180, 180);
        string betText = _game.State == GameState.Betting ? _game.PendingBet.ToString() : _game.Player.CurrentBet.ToString();
        PixelText.RenderText(wrapper, betText, 140, hudY + 25, 255, 200, 50);
        PixelText.RenderText(wrapper, "BEST", 260, hudY + 10, 180, 180, 180);
        PixelText.RenderText(wrapper, _game.HighScore.ToString(), 250, hudY + 25, 180, 180, 180);
        PixelText.RenderText(wrapper, _game.Message, 20, hudY + 60, 255, 255, 255);
        RenderActions(wrapper, windowWidth, hudY);
    }

    private void RenderActions(SdlWrapper wrapper, int windowWidth, int hudY)
    {
        switch (_game.State)
        {
            case GameState.Betting:
                PixelText.RenderText(wrapper, "UP/DOWN", windowWidth - 200, hudY + 10, 150, 220, 150);
                PixelText.RenderText(wrapper, "ENTER", windowWidth - 200, hudY + 25, 150, 220, 150);
                break;

            case GameState.PlayerTurn:
                PixelText.RenderText(wrapper, "H HIT", windowWidth - 200, hudY + 10, 150, 220, 150);
                PixelText.RenderText(wrapper, "S STAND", windowWidth - 200, hudY + 25, 150, 220, 150);
                PixelText.RenderText(wrapper, "D DOUBLE", windowWidth - 200, hudY + 45, 150, 220, 150);
                if (_game.Player.PlayingHand.AllowSplit)
                    PixelText.RenderText(wrapper, "T SPLIT", windowWidth - 200, hudY + 65, 150, 220, 150);
                break;

            case GameState.Payout:
                PixelText.RenderText(wrapper, "ENTER NEXT", windowWidth - 200, hudY + 10, 150, 220, 150);
                break;
        }
    }
}