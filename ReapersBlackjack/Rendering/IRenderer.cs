using ReapersBlackjack.Domain;
using ReapersBlackjack.Persistence.Models;

namespace ReapersBlackjack.Rendering;

public interface IRenderer
{
    void RenderTitle();
    void RenderTable(GameState state, bool hideDealer = true, bool cursedAces = false);
    void RenderCurseSelection(IReadOnlyList<CurseType> choices);
    void RenderGameOver(GameState state);
    void RenderHighScores(List<HighScoreEntry> scores);
    void RenderMessage(string message, string color);
    void RenderActionPrompt(bool canDouble, bool mustDouble);
    void Clear();
}
