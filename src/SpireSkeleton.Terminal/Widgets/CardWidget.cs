using SpireSkeleton.Core.Cards;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class CardWidget
{
    public static string RenderRow(Card card, int? hotkey = null, bool playable = true, int nameWidth = 18)
    {
        var color = TypeColor(card.Type);
        var dim = playable ? "" : AnsiColors.Dim;
        var key = hotkey.HasValue
            ? $"{AnsiColors.BrightYellow}[{hotkey}]{AnsiColors.Reset} "
            : "    ";
        var name = card.Name + (card.Upgraded ? "+" : "");
        if (name.Length > nameWidth) name = name[..(nameWidth - 1)] + ".";
        else name = name.PadRight(nameWidth);
        var typeLabel = card.Type.ToString().ToUpper().PadRight(6);
        var costLabel = $"({card.Cost})";
        return $"  {key}{dim}{color}{name}{AnsiColors.Reset} {dim}{AnsiColors.BrightYellow}{costLabel}{AnsiColors.Reset} {dim}{AnsiColors.Gray}{typeLabel}{AnsiColors.Reset} {dim}{AnsiColors.White}{card.Description}{AnsiColors.Reset}";
    }

    public static string RenderShort(Card card)
    {
        var color = TypeColor(card.Type);
        var name = card.Name + (card.Upgraded ? "+" : "");
        return $"{color}{name}{AnsiColors.Reset} {AnsiColors.BrightYellow}({card.Cost}){AnsiColors.Reset}";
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
}
