using ReapersBlackjack.Domain;

namespace ReapersBlackjack.Input;

public sealed class ConsoleInput : IInputReader
{
    public PlayerAction ReadAction(bool canDouble, bool mustDouble)
    {
        if (mustDouble)
            return PlayerAction.Double;

        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;
            var action = key switch
            {
                ConsoleKey.H => PlayerAction.Hit,
                ConsoleKey.S => PlayerAction.Stand,
                ConsoleKey.D when canDouble => PlayerAction.Double,
                ConsoleKey.Q => PlayerAction.Quit,
                _            => (PlayerAction?)null
            };

            if (action.HasValue)
                return action.Value;
        }
    }

    public string ReadPlayerName()
    {
        try { Console.CursorVisible = true; } catch (IOException) { }
        string? name = Console.ReadLine();
        try { Console.CursorVisible = false; } catch (IOException) { }
        return string.IsNullOrWhiteSpace(name) ? "Stranger" : name.Trim()[..Math.Min(name.Trim().Length, 16)];
    }

    public bool ReadYesNo(string prompt)
    {
        Console.Write(prompt + " [Y/N] ");
        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.Y) return true;
            if (key == ConsoleKey.N) return false;
        }
    }

    public CurseType ReadCurseChoice(IReadOnlyList<CurseType> available)
    {
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (int.TryParse(key.KeyChar.ToString(), out int idx)
                && idx >= 1 && idx <= available.Count)
            {
                return available[idx - 1];
            }
        }
    }
}
