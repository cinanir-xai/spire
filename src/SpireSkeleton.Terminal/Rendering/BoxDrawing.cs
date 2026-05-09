using System.Text;

namespace SpireSkeleton.Terminal.Rendering;

public static class BoxDrawing
{
    public const char TopLeft = '╔';
    public const char TopRight = '╗';
    public const char BottomLeft = '╚';
    public const char BottomRight = '╝';
    public const char Horizontal = '═';
    public const char Vertical = '║';
    public const char TJoinDown = '╦';
    public const char TJoinUp = '╩';
    public const char TJoinRight = '╠';
    public const char TJoinLeft = '╣';
    public const char Cross = '╬';

    public const char SoftTopLeft = '╭';
    public const char SoftTopRight = '╮';
    public const char SoftBottomLeft = '╰';
    public const char SoftBottomRight = '╯';
    public const char SoftHorizontal = '─';
    public const char SoftVertical = '│';

    public static string Top(int width, string color = "") =>
        $"{color}{TopLeft}{new string(Horizontal, Math.Max(0, width - 2))}{TopRight}{AnsiColors.Reset}";

    public static string Bottom(int width, string color = "") =>
        $"{color}{BottomLeft}{new string(Horizontal, Math.Max(0, width - 2))}{BottomRight}{AnsiColors.Reset}";

    public static string Mid(string content, int width, string color = "")
    {
        var visible = StripAnsi(content);
        var pad = Math.Max(0, width - 2 - visible.Length);
        return $"{color}{Vertical}{AnsiColors.Reset}{content}{new string(' ', pad)}{color}{Vertical}{AnsiColors.Reset}";
    }

    public static string SoftTop(int width, string color = "") =>
        $"{color}{SoftTopLeft}{new string(SoftHorizontal, Math.Max(0, width - 2))}{SoftTopRight}{AnsiColors.Reset}";

    public static string SoftBottom(int width, string color = "") =>
        $"{color}{SoftBottomLeft}{new string(SoftHorizontal, Math.Max(0, width - 2))}{SoftBottomRight}{AnsiColors.Reset}";

    public static string SoftMid(string content, int width, string color = "")
    {
        var visible = StripAnsi(content);
        var pad = Math.Max(0, width - 2 - visible.Length);
        return $"{color}{SoftVertical}{AnsiColors.Reset}{content}{new string(' ', pad)}{color}{SoftVertical}{AnsiColors.Reset}";
    }

    public static string Divider(int width, string color = "") =>
        $"{color}{TJoinRight}{new string(Horizontal, Math.Max(0, width - 2))}{TJoinLeft}{AnsiColors.Reset}";

    public static List<string> WrapBox(IEnumerable<string> lines, int width, string color = "")
    {
        var result = new List<string> { Top(width, color) };
        foreach (var line in lines)
        {
            result.Add(Mid(line, width, color));
        }
        result.Add(Bottom(width, color));
        return result;
    }

    public static string StripAnsi(string text)
    {
        var sb = new StringBuilder();
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == '' && i + 1 < text.Length && text[i + 1] == '[')
            {
                i += 2;
                while (i < text.Length && !char.IsLetter(text[i])) i++;
                if (i < text.Length) i++;
                continue;
            }
            sb.Append(text[i]);
            i++;
        }
        return sb.ToString();
    }

    public static string PadVisible(string content, int width)
    {
        var visible = StripAnsi(content).Length;
        return content + new string(' ', Math.Max(0, width - visible));
    }
}
