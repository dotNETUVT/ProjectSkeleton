using ReapersBlackjack.Domain;
using ReapersBlackjack.Exceptions;
using ReapersBlackjack.Input;
using ReapersBlackjack.Persistence;
using ReapersBlackjack.Persistence.Models;
using ReapersBlackjack.Rendering;

namespace ReapersBlackjack.Engine;

public sealed class GameEngine(
    IRenderer renderer,
    IInputReader input,
    HighScoreRepository scores)
{
    private static readonly CurseType[] AllCurses = Enum.GetValues<CurseType>();
    private readonly DealerAI _dealer = new();

    public async Task RunAsync()
    {
        renderer.RenderTitle();

        var topScores = await scores.GetTopScoresAsync();
        renderer.RenderHighScores(topScores);

        Console.Write(Ansi.Color(Ansi.FgCyan, "  Enter your name: "));
        string playerName = input.ReadPlayerName();

        bool playAgain = true;
        while (playAgain)
        {
            var state = new GameState();
            await RunGameAsync(state, playerName);
            playAgain = input.ReadYesNo(Ansi.Color(Ansi.FgYellow, "  Play again?"));
            Console.WriteLine();
        }
    }

    private async Task RunGameAsync(GameState state, string playerName)
    {
        while (!state.IsGameOver)
        {
            PlayRound(state);

            if (state.IsGameOver)
                break;
        }

        renderer.RenderGameOver(state);

        await scores.AddEntryAsync(new HighScoreEntry
        {
            Name = playerName,
            HandsWon = state.HandsWon,
            HandsPlayed = state.HandsPlayed,
            YearsRemaining = state.YearsRemaining,
            Date = DateTime.Now
        });

        var topScores = await scores.GetTopScoresAsync();
        renderer.RenderHighScores(topScores);
    }

    private void PlayRound(GameState state)
    {
        state.NewHand();
        Deal(state);

        bool ca = state.HasCurse(CurseType.CursedAces);
        renderer.RenderTable(state, hideDealer: true, cursedAces: ca);

        // Player turn
        bool quit = DoPlayerTurn(state);
        if (quit) return;

        // Dealer turn
        bool peeks = state.HasCurse(CurseType.DealerPeeks);
        _dealer.Play(state.DealerHand, state.Deck, peeks, state.PlayerHand.GetValue(ca));

        renderer.RenderTable(state, hideDealer: false, cursedAces: ca);

        var result = Evaluate(state);
        ApplyResult(state, result);
        ShowResult(result, state);

        if (!state.IsGameOver && result == RoundResult.PlayerWon)
            OfferCurse(state);

        Console.ReadKey(intercept: true);
    }

    private void Deal(GameState state)
    {
        state.PlayerHand.Add(state.Deck.Draw());
        state.DealerHand.Add(state.Deck.Draw());
        state.PlayerHand.Add(state.Deck.Draw());

        // Dealer second card stays hidden until dealer's turn
        state.DealerHand.Add(state.Deck.DrawFaceDown());

        // BlindHit curse: extra hidden card for player
        if (state.HasCurse(CurseType.BlindHit))
            state.PlayerHand.Add(state.Deck.DrawFaceDown());
    }

    // AI-generated
    private bool DoPlayerTurn(GameState state)
    {
        bool ca = state.HasCurse(CurseType.CursedAces);

        // Instant blackjack — no decisions needed
        if (state.PlayerHand.IsBlackjack)
            return false;

        while (state.PlayerHand.GetValue(ca) <= 21)
        {
            int playerValue = state.PlayerHand.GetValue(ca);
            bool canDouble = state.PlayerHand.Cards.Count == 2;
            bool mustDouble = state.HasCurse(CurseType.ForcedDouble)
                && canDouble
                && playerValue is 10 or 11;

            renderer.RenderActionPrompt(canDouble, mustDouble);

            var action = input.ReadAction(canDouble, mustDouble);

            switch (action)
            {
                case PlayerAction.Quit:
                    state.KillPlayer();
                    return true;

                case PlayerAction.Hit:
                    state.PlayerHand.Add(state.Deck.Draw());
                    renderer.RenderTable(state, hideDealer: true, cursedAces: ca);
                    break;

                case PlayerAction.Stand:
                    return false;

                case PlayerAction.Double:
                    state.PlayerHand.Add(state.Deck.Draw());
                    renderer.RenderTable(state, hideDealer: true, cursedAces: ca);
                    return false;

                default:
                    throw new InvalidGameStateException($"Unknown action: {action}");
            }
        }

        return false;
    }
    // end AI-generated

    // AI-generated
    private static RoundResult Evaluate(GameState state)
    {
        bool ca = state.HasCurse(CurseType.CursedAces);
        int pv = state.PlayerHand.GetValue(ca);
        int dv = state.DealerHand.BestValue;

        if (pv > 21) return RoundResult.DealerWon;
        if (state.DealerHand.IsBust) return RoundResult.PlayerWon;

        return pv.CompareTo(dv) switch
        {
            > 0 => RoundResult.PlayerWon,
            < 0 => RoundResult.DealerWon,
            _   => RoundResult.Push
        };
    }
    // end AI-generated

    private static void ApplyResult(GameState state, RoundResult result)
    {
        switch (result)
        {
            case RoundResult.PlayerWon: state.ApplyWin();  break;
            case RoundResult.DealerWon: state.ApplyLoss(); break;
            case RoundResult.Push:      state.ApplyPush(); break;
        }
    }

    // AI-generated
    private void ShowResult(RoundResult result, GameState state)
    {
        bool ca = state.HasCurse(CurseType.CursedAces);
        int pv = state.PlayerHand.GetValue(ca);
        int dv = state.DealerHand.BestValue;

        switch (result)
        {
            case RoundResult.PlayerWon:
                renderer.RenderMessage(
                    $"YOU WIN  ─  {pv} vs {dv}  ─ Choose a curse card...",
                    Ansi.FgGreen);
                break;

            case RoundResult.DealerWon:
                int toll = state.HasCurse(CurseType.ExtraToll) ? 2 : 1;
                renderer.RenderMessage(
                    $"DEATH WINS  ─  {pv} vs {dv}  " +
                    $"─  -{toll} year{(toll > 1 ? "s" : "")}  ({state.YearsRemaining} remaining)",
                    Ansi.FgRed);
                break;

            case RoundResult.Push:
                string pushMsg = state.HasCurse(CurseType.DeathsTax)
                    ? "PUSH — but Death's Tax claims it as a loss."
                    : "PUSH — no one wins this hand.";
                renderer.RenderMessage(pushMsg, Ansi.FgYellow);
                break;
        }
    }
    // end AI-generated

    // AI-generated
    private void OfferCurse(GameState state)
    {
        var available = AllCurses
            .Where(ct => !state.HasCurse(ct))
            .OrderBy(_ => Random.Shared.Next())
            .Take(3)
            .ToList();

        if (available.Count == 0) return;

        renderer.RenderCurseSelection(available);
        var chosen = input.ReadCurseChoice(available);
        state.AddCurse(new CurseCard(chosen));

        renderer.RenderMessage(
            $"Curse accepted: {new CurseCard(chosen).Name}",
            Ansi.FgMagenta);
    }
    // end AI-generated
}
