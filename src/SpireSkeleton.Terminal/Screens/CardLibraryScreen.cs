using SpireSkeleton.Core.Cards;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class CardLibraryScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly IScreen _back;
    private int _scroll;
    private const int PageSize = 12;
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
        var page = allCards.Skip(_scroll).Take(PageSize).ToList();

        var lines = new List<string>
        {
            "",
            $"  {AnsiColors.BrightYellow}=== CARD LIBRARY ==={AnsiColors.Reset}",
            $"  {AnsiColors.Gray}{AsciiArt.ThinDivider}{AnsiColors.Reset}",
            ""
        };

        foreach (var card in page)
        {
            lines.Add(CardWidget.RenderRow(card));
        }

        var totalPages = (allCards.Count + PageSize - 1) / PageSize;
        var currentPage = _scroll / PageSize + 1;
        lines.Add("");
        lines.Add($"  {AnsiColors.Gray}Page {currentPage} of {totalPages}{AnsiColors.Reset}");
        lines.Add($"  {AnsiColors.Gray}[Left]/[Right] page  [Esc] return{AnsiColors.Reset}");

        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        var allCards = CardLibrary.Factories.Count;
        switch (key.Key)
        {
            case ConsoleKey.RightArrow or ConsoleKey.D or ConsoleKey.PageDown:
                if (_scroll + PageSize < allCards) _scroll += PageSize;
                break;
            case ConsoleKey.LeftArrow or ConsoleKey.A or ConsoleKey.PageUp:
                _scroll = Math.Max(0, _scroll - PageSize);
                break;
            case ConsoleKey.Escape or ConsoleKey.Q:
                ShouldExit = true;
                NextScreen = _back;
                break;
        }
    }
}
