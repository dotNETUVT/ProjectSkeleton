using ReapersBlackjack.Domain;
using ReapersBlackjack.Persistence.Models;

namespace ReapersBlackjack.Rendering;

// AI-generated
public sealed class ConsoleRenderer : IRenderer, IDisposable
{
    private bool _disposed;

    public ConsoleRenderer()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // CursorVisible throws when stdout is redirected (no real TTY)
        try { Console.CursorVisible = false; } catch (IOException) { }
        if (OperatingSystem.IsWindows())
            try { EnableWindowsAnsi(); } catch { }
    }

    private static void EnableWindowsAnsi()
    {
        var handle = NativeMethods.GetStdHandle(-11);
        NativeMethods.GetConsoleMode(handle, out uint mode);
        NativeMethods.SetConsoleMode(handle, mode | 0x0004);
    }

    public void Clear() => Console.Write(Ansi.ClearScreen);

    public void RenderTitle()
    {
        Clear();
        Console.WriteLine();
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ██████╗ ███████╗ █████╗ ██████╗ ███████╗██████╗ "));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔════╝██╔══██╗"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgRed,
            "  ██████╔╝█████╗  ███████║██████╔╝█████╗  ██████╔╝"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgRed,
            "  ██╔══██╗██╔══╝  ██╔══██║██╔═══╝ ██╔══╝  ██╔══██╗"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ██║  ██║███████╗██║  ██║██║     ███████╗██║  ██║"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝╚═╝     ╚══════╝╚═╝  ╚═╝"));
        Console.WriteLine();
        Console.WriteLine(Ansi.BoldColor(Ansi.FgMagenta,
            "        ♠  B L A C K J A C K  vs  D E A T H  ♠"));
        Console.WriteLine();
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            "  Win a hand → earn a Curse Card.  Lose a hand → lose a year of life."));
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            "  Reach 0 years and Death wins. Survive as long as you can."));
        Console.WriteLine();
    }

    public void RenderTable(GameState state, bool hideDealer = true, bool cursedAces = false)
    {
        Clear();
        RenderStatusBar(state);
        Console.WriteLine();

        Console.WriteLine(Ansi.BoldColor(Ansi.FgGray, "  ─── DEATH'S HAND ───"));
        RenderHand(state.DealerHand, hideDealer);
        if (!hideDealer)
        {
            Console.WriteLine(Ansi.Color(Ansi.FgGray,
                $"  Value: {state.DealerHand.BestValue}"));
        }
        Console.WriteLine();

        Console.WriteLine(Ansi.BoldColor(Ansi.FgGray, "  ─── YOUR HAND ───"));
        RenderHand(state.PlayerHand, false);
        Console.WriteLine(Ansi.Color(Ansi.FgYellow,
            $"  Value: {state.PlayerHand.GetValue(cursedAces)}"));
        Console.WriteLine();

        if (state.ActiveCurses.Count > 0)
        {
            Console.Write(Ansi.Color(Ansi.FgMagenta, "  Active Curses: "));
            Console.WriteLine(string.Join("  ",
                state.ActiveCurses.Select(c => Ansi.Color(Ansi.FgMagenta, $"[{c.Name}]"))));
            Console.WriteLine();
        }
    }

    private static void RenderHand(Hand hand, bool hideAll)
    {
        var cards = hand.Cards;
        if (cards.Count == 0) return;

        // Top row
        Console.Write("  ");
        foreach (var c in cards)
            Console.Write(hideAll ? "┌─────┐  " : "┌─────┐  ");
        Console.WriteLine();

        // Rank row
        Console.Write("  ");
        foreach (var c in cards)
        {
            if (hideAll || c.FaceDown)
            {
                Console.Write(Ansi.Color(Ansi.FgGray, "│░░░░░│  "));
            }
            else
            {
                string rankColor = c.IsRed ? Ansi.FgRed : Ansi.FgWhite;
                string sym = c.Symbol.PadRight(2);
                Console.Write($"│{Ansi.BoldColor(rankColor, sym)}   │  ");
            }
        }
        Console.WriteLine();

        // Middle suit row
        Console.Write("  ");
        foreach (var c in cards)
        {
            if (hideAll || c.FaceDown)
                Console.Write(Ansi.Color(Ansi.FgGray, "│░░░░░│  "));
            else
            {
                string rankColor = c.IsRed ? Ansi.FgRed : Ansi.FgWhite;
                Console.Write($"│  {Ansi.BoldColor(rankColor, c.SuitSymbol)}  │  ");
            }
        }
        Console.WriteLine();

        // Bottom rank row
        Console.Write("  ");
        foreach (var c in cards)
        {
            if (hideAll || c.FaceDown)
                Console.Write(Ansi.Color(Ansi.FgGray, "│░░░░░│  "));
            else
            {
                string rankColor = c.IsRed ? Ansi.FgRed : Ansi.FgWhite;
                string sym = c.Symbol.PadLeft(2);
                Console.Write($"│   {Ansi.BoldColor(rankColor, sym)}│  ");
            }
        }
        Console.WriteLine();

        // Bottom border
        Console.Write("  ");
        foreach (var _ in cards)
            Console.Write("└─────┘  ");
        Console.WriteLine();
    }

    private static void RenderStatusBar(GameState state)
    {
        string years = state.YearsRemaining <= 5
            ? Ansi.BoldColor(Ansi.FgRed, $"{state.YearsRemaining} yrs")
            : Ansi.BoldColor(Ansi.FgGreen, $"{state.YearsRemaining} yrs");

        Console.WriteLine(
            $"  {Ansi.BoldColor(Ansi.FgCyan, "LIFE:")} {years}   " +
            $"{Ansi.Color(Ansi.FgGray, "Hands:")} {state.HandsWon}/{state.HandsPlayed}   " +
            $"{Ansi.Color(Ansi.FgGray, "Curses:")} {state.ActiveCurses.Count}"
        );
    }

    public void RenderActionPrompt(bool canDouble, bool mustDouble)
    {
        if (mustDouble)
        {
            Console.WriteLine(Ansi.BoldColor(Ansi.FgMagenta,
                "  [FORCED DOUBLE] Press any key to double down..."));
            return;
        }

        Console.Write(Ansi.Color(Ansi.FgYellow, "  [H]it  [S]tand"));
        if (canDouble)
            Console.Write(Ansi.Color(Ansi.FgYellow, "  [D]ouble"));
        Console.WriteLine(Ansi.Color(Ansi.FgGray, "  [Q]uit"));
    }

    public void RenderCurseSelection(IReadOnlyList<CurseType> choices)
    {
        Console.WriteLine(Ansi.BoldColor(Ansi.FgMagenta,
            "\n  ☠  Death offers you a curse as reward for winning:"));
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            "  (These curses apply to ALL future hands)\n"));

        for (int i = 0; i < choices.Count; i++)
        {
            var curse = new Domain.CurseCard(choices[i]);
            Console.WriteLine(
                $"  {Ansi.BoldColor(Ansi.FgRed, $"[{i + 1}]")} " +
                $"{Ansi.BoldColor(Ansi.FgWhite, curse.Name)}" +
                $"  {Ansi.Color(Ansi.FgGray, curse.Description)}"
            );
        }
        Console.WriteLine();
    }

    public void RenderGameOver(GameState state)
    {
        Clear();
        Console.WriteLine();
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ╔══════════════════════════════════╗"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ║         YOU ARE DEAD             ║"));
        Console.WriteLine(Ansi.BoldColor(Ansi.FgDarkRed,
            "  ╚══════════════════════════════════╝"));
        Console.WriteLine();
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            $"  Hands won:    {state.HandsWon}"));
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            $"  Hands played: {state.HandsPlayed}"));
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            $"  Curses earned: {state.ActiveCurses.Count}"));
        Console.WriteLine();
        if (state.ActiveCurses.Count > 0)
        {
            Console.WriteLine(Ansi.Color(Ansi.FgMagenta, "  Your curses:"));
            foreach (var c in state.ActiveCurses)
                Console.WriteLine(Ansi.Color(Ansi.FgMagenta, $"    • {c.Name}"));
            Console.WriteLine();
        }
    }

    public void RenderHighScores(List<HighScoreEntry> scores)
    {
        Console.WriteLine(Ansi.BoldColor(Ansi.FgYellow, "  ── HIGH SCORES ──────────────────────────────"));
        if (scores.Count == 0)
        {
            Console.WriteLine(Ansi.Color(Ansi.FgGray, "  No scores yet. Be the first to die."));
            Console.WriteLine();
            return;
        }

        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            $"  {"#",-3} {"Name",-17} {"Won",-6} {"Played",-8} {"Yrs Left",-10} {"Date"}"));
        Console.WriteLine(Ansi.Color(Ansi.FgGray,
            "  " + new string('─', 55)));

        foreach (var (entry, idx) in scores.Select((e, i) => (e, i + 1)))
        {
            string line = $"  {idx,-3} {entry.Name,-17} {entry.HandsWon,-6} {entry.HandsPlayed,-8} {entry.YearsRemaining,-10} {entry.Date:yyyy-MM-dd}";
            string color = idx == 1 ? Ansi.FgYellow : Ansi.FgWhite;
            Console.WriteLine(Ansi.Color(color, line));
        }
        Console.WriteLine();
    }

    public void RenderMessage(string message, string color)
    {
        Console.WriteLine($"\n  {color}{message}{Ansi.Reset}\n");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { Console.CursorVisible = true; } catch (IOException) { }
        Console.Write(Ansi.Reset);
    }
}
// end AI-generated

// P/Invoke to enable ANSI on Windows console — kept minimal, not AI
internal static class NativeMethods
{
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    internal static extern nint GetStdHandle(int nStdHandle);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    internal static extern bool GetConsoleMode(nint handle, out uint mode);

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    internal static extern bool SetConsoleMode(nint handle, uint mode);
}
