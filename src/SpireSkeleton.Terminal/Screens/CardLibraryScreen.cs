using SpireSkeleton.Core.Cards;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class CardLibraryScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly IScreen _back;
    private int _scroll;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public CardLibraryScreen(ConsoleRenderer renderer, IScreen back)
    {
        _renderer = renderer;
        _back = back;
    }

    public void Render()
    {
        var allCards = CardLibrary.Factories.Values.Select(f => f()).ToList();
        var pageSize = 4;
        var page = allCards.Skip(_scroll).Take(pageSize).ToList();

        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightYellow}═══ CARD LIBRARY ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ""
        };

        var rows = page.Select((c, i) => CardWidget.Render(c, true, null)).ToList();
        if (rows.Count > 0)
        {
            var combined = StackRow(rows);
            lines.AddRange(combined);
        }

        lines.Add("");
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}Page {_scroll / pageSize + 1} of {(allCards.Count + pageSize - 1) / pageSize}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}←/→ pages  ESC return{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));

        _renderer.DrawFrame(lines);
    }

    private static List<string> StackRow(List<List<string>> cards)
    {
        if (cards.Count == 0) return new List<string>();
        var height = cards.Max(c => c.Count);
        var result = new List<string>();
        for (var i = 0; i < height; i++)
        {
            var row = "  ";
            foreach (var card in cards)
            {
                var line = i < card.Count ? card[i] : new string(' ', CardWidget.CardWidth);
                row += line + "  ";
            }
            result.Add(row);
        }
        return result;
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        var allCards = CardLibrary.Factories.Count;
        switch (key.Key)
        {
            case ConsoleKey.RightArrow or ConsoleKey.D or ConsoleKey.PageDown:
                if (_scroll + 4 < allCards) _scroll += 4;
                break;
            case ConsoleKey.LeftArrow or ConsoleKey.A or ConsoleKey.PageUp:
                _scroll = Math.Max(0, _scroll - 4);
                break;
            case ConsoleKey.Escape or ConsoleKey.Q:
                ShouldExit = true;
                NextScreen = _back;
                break;
        }
    }
}
