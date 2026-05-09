namespace SpireSkeleton.Terminal.Rendering;

public static class AnsiColors
{
    public const string Reset = "[0m";
    public const string Bold = "[1m";
    public const string Dim = "[2m";
    public const string Italic = "[3m";
    public const string Underline = "[4m";
    public const string Reverse = "[7m";

    public const string Black = "[30m";
    public const string Red = "[31m";
    public const string Green = "[32m";
    public const string Yellow = "[33m";
    public const string Blue = "[34m";
    public const string Magenta = "[35m";
    public const string Cyan = "[36m";
    public const string White = "[37m";
    public const string Gray = "[90m";
    public const string BrightRed = "[91m";
    public const string BrightGreen = "[92m";
    public const string BrightYellow = "[93m";
    public const string BrightBlue = "[94m";
    public const string BrightMagenta = "[95m";
    public const string BrightCyan = "[96m";
    public const string BrightWhite = "[97m";

    public const string BgBlack = "[40m";
    public const string BgRed = "[41m";
    public const string BgGreen = "[42m";
    public const string BgYellow = "[43m";
    public const string BgBlue = "[44m";
    public const string BgMagenta = "[45m";
    public const string BgCyan = "[46m";
    public const string BgWhite = "[47m";

    public const string ClearScreen = "[2J[H";
    public const string HideCursor = "[?25l";
    public const string ShowCursor = "[?25h";

    public static string Color(string text, string color) => $"{color}{text}{Reset}";
    public static string Move(int row, int column) => $"[{row};{column}H";
    public static string Rgb(int r, int g, int b) => $"[38;2;{r};{g};{b}m";
    public static string BgRgb(int r, int g, int b) => $"[48;2;{r};{g};{b}m";
}
