using System;
using System.Collections.Generic;
using Silk.NET.Maths;
using Silk.NET.SDL;
using Blackjack.Game;
using Blackjack.Models;

namespace Blackjack.Rendering;

public class TableRenderer : IRenderable
{
    private readonly TextureManager _textureManager;
    private readonly TextRenderer _textRenderer;
    private readonly BlackjackGame _game;

    private readonly List<CardRenderer> _cardRenderers = new();
    private readonly List<ButtonRenderer> _buttons = new();
    private ButtonRenderer betMinus;
    private ButtonRenderer betPlus;
    private ButtonRenderer playBtn;
    private ButtonRenderer hitBtn;
    private ButtonRenderer standBtn;
    private ButtonRenderer doubleBtn;
    private ButtonRenderer nextBtn;
    private ButtonRenderer restartBtn;
    private ButtonRenderer sideNewGameBtn;
    private ButtonRenderer sideContinueBtn;

    public TableRenderer(TextureManager textureManager, TextRenderer textRenderer, BlackjackGame game)
    {
        _textureManager = textureManager;
        _textRenderer = textRenderer;
        _game = game;

        int y = 700;
        
        
        betMinus = new ButtonRenderer(_textRenderer, "-", 250, y, 40, 40, _game.DecreaseBet);
        betPlus = new ButtonRenderer(_textRenderer, "+", 300, y, 40, 40, _game.IncreaseBet);
        playBtn = new ButtonRenderer(_textRenderer, "JOACA", 360, y, 100, 40, () => { SyncCards(); _game.Deal(); });
        
        hitBtn = new ButtonRenderer(_textRenderer, "TRAGE", 250, y, 100, 40, () => { _game.Hit(); SyncCards(); });
        standBtn = new ButtonRenderer(_textRenderer, "STAI", 360, y, 100, 40, () => { _game.Stand(); SyncCards(); });
        doubleBtn = new ButtonRenderer(_textRenderer, "DUBLU", 470, y, 100, 40, () => { _game.DoubleDown(); SyncCards(); });

        nextBtn = new ButtonRenderer(_textRenderer, "MANA NOUA", 350, y, 150, 40, () => { _cardRenderers.Clear(); _game.NewRound(); });
        
        restartBtn = new ButtonRenderer(_textRenderer, "IA CREDIT", 320, 350, 160, 40, () => { _cardRenderers.Clear(); _game.ResetGame(); });

        sideNewGameBtn = new ButtonRenderer(_textRenderer, "JOC NOU", 805, 200, 190, 40, () => { _cardRenderers.Clear(); _game.ResetGame(); });
        sideContinueBtn = new ButtonRenderer(_textRenderer, "CONTINUA", 805, 260, 190, 40, () => { _game.ContinueGame(); });

        _buttons.Add(betMinus);
        _buttons.Add(betPlus);
        _buttons.Add(playBtn);
        _buttons.Add(hitBtn);
        _buttons.Add(standBtn);
        _buttons.Add(doubleBtn);
        _buttons.Add(nextBtn);
        _buttons.Add(restartBtn);
        _buttons.Add(sideNewGameBtn);
        _buttons.Add(sideContinueBtn);
    }

    private void SyncCards()
    {
        int startX = 600; 
        int startY = 100;
        int dealSpacing = 40;

        var newRenderers = new List<CardRenderer>();

        for (int i = 0; i < _game.DealerHand.Cards.Count; i++)
        {
            var c = _game.DealerHand.Cards[i];
            int tx = 350 + i * dealSpacing;
            int ty = 100;
            bool isHidden = i == 1 && (_game.State == GameState.Dealing || _game.State == GameState.PlayerTurn);
            
            var existing = _cardRenderers.Find(cr => cr.Card == c);
            if (existing != null)
            {
                existing.IsHidden = isHidden;
                newRenderers.Add(existing);
            }
            else
            {
                newRenderers.Add(new CardRenderer(_textureManager, c, startX, startY, tx, ty, isHidden));
            }
        }

        for (int i = 0; i < _game.PlayerHand.Cards.Count; i++)
        {
            var c = _game.PlayerHand.Cards[i];
            int tx = 350 + i * dealSpacing;
            int ty = 400;
            
            var existing = _cardRenderers.Find(cr => cr.Card == c);
            if (existing != null)
            {
                existing.IsHidden = false;
                newRenderers.Add(existing);
            }
            else
            {
                newRenderers.Add(new CardRenderer(_textureManager, c, startX, startY, tx, ty, false));
            }
        }

        _cardRenderers.Clear();
        _cardRenderers.AddRange(newRenderers);
    }

    public void Update(double deltaTime)
    {
        foreach (var card in _cardRenderers)
        {
            card.Update(deltaTime);
        }

        betMinus.IsEnabled = _game.State == GameState.Betting;
        betPlus.IsEnabled = _game.State == GameState.Betting;
        playBtn.IsEnabled = _game.State == GameState.Betting && _game.CurrentBet <= _game.Money;
        hitBtn.IsEnabled = _game.State == GameState.PlayerTurn;
        standBtn.IsEnabled = _game.State == GameState.PlayerTurn;
        doubleBtn.IsEnabled = _game.State == GameState.PlayerTurn && _game.Money >= _game.CurrentBet && _game.PlayerHand.Cards.Count == 2;
        nextBtn.IsEnabled = _game.State == GameState.RoundOver;
        restartBtn.IsEnabled = _game.State == GameState.GameOver;

        sideNewGameBtn.IsEnabled = true;
        sideContinueBtn.IsEnabled = true;
        
        if (_game.SavedMoney > 0)
        {
            sideContinueBtn.Text = $"CONTINUA (${_game.SavedMoney})";
        }
        else
        {
            sideContinueBtn.Text = "CONTINUA";
        }

        int totalVisualCards = _cardRenderers.Count;
        int totalLogicalCards = _game.PlayerHand.Cards.Count + _game.DealerHand.Cards.Count;
        
        if (totalVisualCards != totalLogicalCards)
        {
            SyncCards();
        }
        
        if (_game.State == GameState.DealerTurn || _game.State == GameState.RoundOver || _game.State == GameState.GameOver)
        {
            if (_cardRenderers.Count >= 2 && _game.DealerHand.Cards.Count >= 2)
            {
                 _cardRenderers[1].IsHidden = false; 
            }
        }
    }

    public void HandleMouseMotion(int x, int y)
    {
        foreach (var btn in _buttons)
        {
            btn.IsHovered = btn.IsEnabled && btn.Contains(x, y);
        }
    }

    public void HandleMouseClick(int x, int y)
    {
        foreach (var btn in _buttons)
        {
            if (btn.IsEnabled && btn.Contains(x, y))
            {
                btn.OnClick?.Invoke();
                return;
            }
        }
    }

    public unsafe void Render(IntPtr rendererPtr, Sdl sdl)
    {
        var renderer = (Renderer*)rendererPtr;

        sdl.SetRenderDrawColor(renderer, 10, 92, 54, 255); 
        sdl.RenderClear(renderer);

        var deckRect = new Rectangle<int>(600, 100, 80, 120);
        sdl.SetRenderDrawColor(renderer, 26, 58, 107, 255);
        sdl.RenderFillRect(renderer, ref deckRect);
        sdl.SetRenderDrawColor(renderer, 201, 162, 39, 255);
        sdl.RenderDrawRect(renderer, ref deckRect);

        foreach (var card in _cardRenderers)
        {
            card.Render(rendererPtr, sdl);
        }

        if (_game.State != GameState.Menu)
        {
            RenderText(rendererPtr, sdl, $"Bani: ${_game.Money}", 20, 20, 24, SixLabors.ImageSharp.Color.Gold);
            RenderText(rendererPtr, sdl, $"Pariu: ${_game.CurrentBet}", 20, 50, 24, SixLabors.ImageSharp.Color.White);
            RenderText(rendererPtr, sdl, $"Bani Dealer: ${_game.DealerMoney}", 550, 20, 24, SixLabors.ImageSharp.Color.LightCoral);

            if (_game.State == GameState.Betting)
            {
                RenderText(rendererPtr, sdl, "Plasati pariul", 310, 250, 32, SixLabors.ImageSharp.Color.White);
                RenderText(rendererPtr, sdl, $"${_game.CurrentBet}", 360, 300, 48, SixLabors.ImageSharp.Color.Gold);
            }

            if (_game.History.Count > 0)
            {
                RenderText(rendererPtr, sdl, "Istoric:", 20, 380, 20, SixLabors.ImageSharp.Color.LightGray);
                int hy = 410;
                foreach (var h in _game.History)
                {
                    var hColor = h.StartsWith("+") ? SixLabors.ImageSharp.Color.LightGreen : (h.StartsWith("-") ? SixLabors.ImageSharp.Color.Red : SixLabors.ImageSharp.Color.Gold);
                    RenderText(rendererPtr, sdl, h, 20, hy, 16, hColor);
                    hy += 25;
                }
            }
        }

        if (_game.State != GameState.Betting && _game.PlayerHand.Cards.Count > 0)
        {
            RenderText(rendererPtr, sdl, $"Scor: {_game.PlayerHand.Score}", 350, 530, 20, SixLabors.ImageSharp.Color.White);
        }

        if (_game.State == GameState.DealerTurn || _game.State == GameState.RoundOver || _game.State == GameState.GameOver)
        {
            if (_game.DealerHand.Cards.Count > 0)
            {
                 RenderText(rendererPtr, sdl, $"Scor Dealer: {_game.DealerHand.Score}", 350, 230, 20, SixLabors.ImageSharp.Color.White);
            }
        }

        if (!string.IsNullOrEmpty(_game.RoundMessage) && _game.State != GameState.GameOver)
        {
            var msgColor = _game.RoundMessage.Contains("castigat") 
                ? SixLabors.ImageSharp.Color.LightGreen 
                : (_game.RoundMessage.Contains("Egalitate") 
                    ? SixLabors.ImageSharp.Color.Gold 
                    : SixLabors.ImageSharp.Color.Red);
            RenderText(rendererPtr, sdl, _game.RoundMessage, 300, 600, 28, msgColor);
        }

        if (_game.State == GameState.Menu)
        {
            RenderText(rendererPtr, sdl, "BINE AI VENIT LA BLACKJACK", 220, 300, 32, SixLabors.ImageSharp.Color.White);
            RenderText(rendererPtr, sdl, "Alege o actiune din meniul lateral", 240, 350, 24, SixLabors.ImageSharp.Color.LightGray);
        }

        if (_game.State == GameState.GameOver)
        {
            sdl.SetRenderDrawBlendMode(renderer, BlendMode.Blend);
            sdl.SetRenderDrawColor(renderer, 0, 0, 0, 180);
            var screenRect = new Rectangle<int>(0, 0, 2000, 2000);
            sdl.RenderFillRect(renderer, ref screenRect);
            sdl.SetRenderDrawBlendMode(renderer, BlendMode.None);

            var modalRect = new Rectangle<int>(100, 200, 600, 250);
            sdl.SetRenderDrawColor(renderer, 40, 40, 40, 255);
            sdl.RenderFillRect(renderer, ref modalRect);
            sdl.SetRenderDrawColor(renderer, 200, 200, 200, 255);
            sdl.RenderDrawRect(renderer, ref modalRect);

            var msgColor = _game.RoundMessage.Contains("fara bani") ? SixLabors.ImageSharp.Color.Red : SixLabors.ImageSharp.Color.Gold;
            RenderText(rendererPtr, sdl, _game.RoundMessage, 120, 250, 28, msgColor);
        }

        var sideRect = new Rectangle<int>(800, 0, 200, 800);
        sdl.SetRenderDrawColor(renderer, 40, 40, 40, 255);
        sdl.RenderFillRect(renderer, ref sideRect);
        
        sdl.SetRenderDrawColor(renderer, 100, 100, 100, 255);
        sdl.RenderDrawRect(renderer, ref sideRect);

        RenderText(rendererPtr, sdl, "MENIU", 840, 50, 32, SixLabors.ImageSharp.Color.White);

        foreach (var btn in _buttons)
        {
            btn.Render(rendererPtr, sdl);
        }
    }

    private unsafe void RenderText(IntPtr rendererPtr, Sdl sdl, string text, int x, int y, float size, SixLabors.ImageSharp.Color color)
    {
        IntPtr tex = _textRenderer.GetTextTexture(text, size, color);
        if (tex != IntPtr.Zero)
        {
            uint format;
            int access;
            int w, h;
            sdl.QueryTexture((Texture*)tex, &format, &access, &w, &h);
            var rect = new Rectangle<int>(x, y, w, h);
            sdl.RenderCopy((Renderer*)rendererPtr, (Texture*)tex, null, ref rect);
        }
    }
}
