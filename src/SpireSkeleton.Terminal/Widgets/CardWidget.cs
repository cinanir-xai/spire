using SpireSkeleton.Core.Cards;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class CardWidget
{
    public const int CardWidth = 22;
    public const int CardHeight = 9;

    public static List<string> Render(Card card, bool playable = true, int? hotkey = null)
    {
        var color = TypeColor(card.Type);
        var dim = playable ? "" : AnsiColors.Dim;

        var top = $"{dim}{color}{BoxDrawing.SoftTopLeft}{new string(BoxDrawing.SoftHorizontal, CardWidth - 2)}{BoxDrawing.SoftTopRight}{AnsiColors.Reset}";
        var bottom = $"{dim}{color}{BoxDrawing.SoftBottomLeft}{new string(BoxDrawing.SoftHorizontal, CardWidth - 2)}{BoxDrawing.SoftBottomRight}{AnsiColors.Reset}";

        var lines = new List<string> { top };
        var keyLabel = hotkey.HasValue ? $"{AnsiColors.BrightYellow}[{hotkey}]{AnsiColors.Reset} " : "";
        var costLabel = $"{AnsiColors.BrightYellow}{card.Cost}◆{AnsiColors.Reset}";
        var headerInner = $" {keyLabel}{costLabel} {dim}{color}{Truncate(card.Name, CardWidth - 8 - (hotkey.HasValue ? 4 : 0))}{AnsiColors.Reset}";
        lines.Add(MidLine(headerInner, color, dim));

        var typeLabel = $"  {dim}{AnsiColors.Gray}[{card.Type}]{(card.Upgraded ? "+" : "")}{AnsiColors.Reset}";
        lines.Add(MidLine(typeLabel, color, dim));

        lines.Add(MidLine($"  {dim}{color}{new string('─', CardWidth - 6)}{AnsiColors.Reset}", color, dim));

        var desc = WrapDescription(card.Description, CardWidth - 4);
        for (var i = 0; i < CardHeight - 5; i++)
        {
            var line = i < desc.Count ? $"  {dim}{AnsiColors.BrightWhite}{desc[i]}{AnsiColors.Reset}" : "";
            lines.Add(MidLine(line, color, dim));
        }

        lines.Add(bottom);
        return lines;
    }

    private static string MidLine(string content, string color, string dim)
    {
        var visible = BoxDrawing.StripAnsi(content);
        var pad = Math.Max(0, CardWidth - 2 - visible.Length);
        return $"{dim}{color}{BoxDrawing.SoftVertical}{AnsiColors.Reset}{content}{new string(' ', pad)}{dim}{color}{BoxDrawing.SoftVertical}{AnsiColors.Reset}";
    }

    public static string TypeColor(CardType type) => type switch
    {
        CardType.Attack => AnsiColors.BrightRed,
        CardType.Skill => AnsiColors.BrightGreen,
        CardType.Power => AnsiColors.BrightMagenta,
        CardType.Status => AnsiColors.Gray,
        CardType.Curse => AnsiColors.Magenta,
        _ => AnsiColors.White
    };

    private static string Truncate(string text, int max) =>
        text.Length <= max ? text : text[..(max - 1)] + "…";

    public static List<string> WrapDescription(string text, int width)
    {
        var lines = new List<string>();
        var words = text.Split(' ');
        var current = "";
        foreach (var word in words)
        {
            if ((current + " " + word).Trim().Length > width)
            {
                if (current.Length > 0) lines.Add(current);
                current = word;
            }
            else
            {
                current = (current + " " + word).Trim();
            }
        }
        if (current.Length > 0) lines.Add(current);
        return lines;
    }
}
