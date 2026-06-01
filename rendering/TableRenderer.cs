namespace TheAdventure;

public sealed class TableRenderer: IRenderable
{
    private readonly Blackjack _game;

    public TableRenderer(Blackjack game)
    {
        _game = game;
    }

    public void Render(SdlWrapper wrapper, int windowWidth, int windowHeight)
    {
        wrapper.FillRect(0, 0, windowWidth, windowHeight, 30, 95, 25);
        RenderDealerArea(wrapper, windowWidth);
        RenderPlayerArea(wrapper, windowWidth, windowHeight);
    }

    private void RenderDealerArea(SdlWrapper wrapper, int windowWidth)
    {
        int startX = 30;
        int startY = 30;
        PixelText.RenderText(wrapper, "DEALER", startX, startY, 200, 200, 200);
        
        // only show dealer's score when cards are facing up
        if (_game.Dealer.Hand.Cards.Count > 0 && _game.Dealer.Hand.Cards.All(c => c.FaceUp))
        {
            string score = _game.Dealer.Hand.Value.ToString();
            PixelText.RenderText(wrapper, score, startX + 80, startY, 255, 220, 50);
        }

        int cardX = startX;
        int cardY = startY + PixelText.CharHeight + 20;
        foreach(Card card in _game.Dealer.Hand.Cards)
        {
            new CardRenderer(card, cardX, cardY).Render(wrapper, 0, 0);
            cardX += CardRenderer.CardWidth + 8;
        }
    }

    private void RenderPlayerArea(SdlWrapper wrapper, int windowWidth, int windowHeight)
    {
        int startY = windowHeight / 2 + 15;
        int startX = 30;
        PixelText.RenderText(wrapper, "PLAYER", startX, startY, 200, 200, 200);

        // render each hand
        int handOffsetX = startX;
        for(int i = 0; i < _game.Player.Hands.Count; i++)
        {
            Hand hand = _game.Player.Hands[i];
            bool isActive = i == _game.Player.PlayingHandIndex;
            byte brightness = isActive ? (byte)255 : (byte)160;
            string score = hand.Value.ToString();
            PixelText.RenderText(wrapper, score, handOffsetX, startY + PixelText.CharHeight + 4, 255, brightness, 50);
            int cardX = handOffsetX;
            int cardY = startY + PixelText.CharHeight + 30;

            foreach(Card card in hand.Cards)
            {
                new CardRenderer(card, cardX, cardY).Render(wrapper, 0, 0);
                cardX += CardRenderer.CardWidth + 8;
            }

            if(_game.State == GameState.Payout && i < _game.LastResults.Count)
            {
                string result = _game.LastResults[i] switch
                {
                    HandResult.Win => "WIN",
                    HandResult.Blackjack => "WIN",
                    HandResult.Lose => "LOSE",
                    HandResult.Bust => "BUST",
                    HandResult.Push => "PUSH",
                    _ => "",
                };

                PixelText.RenderText(wrapper, result, handOffsetX, cardY + CardRenderer.CardHeight + 8, 255, 255, 100);
            }
            handOffsetX += hand.Cards.Count * (CardRenderer.CardWidth + 8) + 20;
        }
    }
}