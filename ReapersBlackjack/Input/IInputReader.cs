using ReapersBlackjack.Domain;

namespace ReapersBlackjack.Input;

public interface IInputReader
{
    PlayerAction ReadAction(bool canDouble, bool mustDouble);
    string ReadPlayerName();
    bool ReadYesNo(string prompt);
    CurseType ReadCurseChoice(IReadOnlyList<CurseType> available);
}
