namespace ReapersBlackjack.Rendering;

public static class Ansi
{
    public const string Reset       = "\x1b[0m";
    public const string Bold        = "\x1b[1m";
    public const string Dim         = "\x1b[2m";

    public const string FgRed       = "\x1b[91m";
    public const string FgDarkRed   = "\x1b[31m";
    public const string FgWhite     = "\x1b[97m";
    public const string FgGray      = "\x1b[90m";
    public const string FgYellow    = "\x1b[93m";
    public const string FgCyan      = "\x1b[96m";
    public const string FgMagenta   = "\x1b[95m";
    public const string FgGreen     = "\x1b[92m";

    public const string BgDarkGray  = "\x1b[100m";
    public const string BgBlack     = "\x1b[40m";

    public static string ClearScreen     => "\x1b[2J\x1b[H";
    public static string HideCursor      => "\x1b[?25l";
    public static string ShowCursor      => "\x1b[?25h";

    public static string MoveTo(int row, int col) => $"\x1b[{row};{col}H";

    public static string Color(string fg, string text) => $"{fg}{text}{Reset}";
    public static string BoldColor(string fg, string text) => $"{Bold}{fg}{text}{Reset}";
}
