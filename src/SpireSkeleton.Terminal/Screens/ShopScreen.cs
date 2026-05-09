using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Core.Relics;
using SpireSkeleton.Core.Rewards;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class ShopScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private readonly List<(Card Card, int Price)> _cardStock;
    private readonly List<(Relic Relic, int Price)> _relicStock;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public ShopScreen(ConsoleRenderer renderer, RunContext run)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Shop;
        _cardStock = StockCards();
        _relicStock = StockRelics();
    }

    private List<(Card Card, int Price)> StockCards()
    {
        var generator = new RewardGenerator(_run.Rng);
        var cards = generator.GenerateCardChoices(false);
        return cards.Select(c => (c, _run.Rng.Next(45, 76))).ToList();
    }

    private List<(Relic Relic, int Price)> StockRelics()
    {
        return RelicLibrary.AllCommon().Take(2).Select(r => (r, _run.Rng.Next(140, 175))).ToList();
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightYellow}═══ MERCHANT'S SHOP ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            ConsoleRenderer.Center($"{AnsiColors.Gray}A robed figure unfurls a velvet cloth, revealing wares.{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            $"  {AnsiColors.BrightWhite}Your gold: {AnsiColors.BrightYellow}${_run.Player.Gold}{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.BrightWhite}— Cards —{AnsiColors.Reset}"
        };
        for (var i = 0; i < _cardStock.Count; i++)
        {
            var (card, price) = _cardStock[i];
            var afford = _run.Player.Gold >= price;
            var priceColor = afford ? AnsiColors.BrightYellow : AnsiColors.BrightRed;
            lines.Add($"  {AnsiColors.BrightYellow}[{i + 1}]{AnsiColors.Reset} {CardWidget.TypeColor(card.Type)}{card.Name}{AnsiColors.Reset} — {priceColor}${price}{AnsiColors.Reset} {AnsiColors.Gray}({card.Description}){AnsiColors.Reset}");
        }
        lines.Add("");
        lines.Add($"  {AnsiColors.BrightWhite}— Relics —{AnsiColors.Reset}");
        for (var i = 0; i < _relicStock.Count; i++)
        {
            var (relic, price) = _relicStock[i];
            var afford = _run.Player.Gold >= price;
            var priceColor = afford ? AnsiColors.BrightYellow : AnsiColors.BrightRed;
            lines.Add($"  {AnsiColors.BrightYellow}[{(char)('A' + i)}]{AnsiColors.Reset} {AnsiColors.BrightYellow}◈ {relic.Name}{AnsiColors.Reset} — {priceColor}${price}{AnsiColors.Reset} {AnsiColors.Gray}({relic.Description}){AnsiColors.Reset}");
        }
        lines.Add("");
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}1-9 buy card · A-Z buy relic · ENTER leave{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Escape)
        {
            ShouldExit = true;
            NextScreen = new MapScreen(_renderer, _run);
            return;
        }
        if (char.IsDigit(key.KeyChar))
        {
            var idx = key.KeyChar - '1';
            if (idx < 0 || idx >= _cardStock.Count) return;
            var (card, price) = _cardStock[idx];
            if (_run.Player.Gold >= price)
            {
                _run.Player.Gold -= price;
                _run.Player.MasterDeck.Add(card);
                _cardStock.RemoveAt(idx);
            }
            return;
        }
        if (char.IsLetter(key.KeyChar))
        {
            var idx = char.ToUpper(key.KeyChar) - 'A';
            if (idx < 0 || idx >= _relicStock.Count) return;
            var (relic, price) = _relicStock[idx];
            if (_run.Player.Gold >= price)
            {
                _run.Player.Gold -= price;
                _run.Player.Relics.Add(relic);
                relic.Subscribe(_run.Events, _run);
                _relicStock.RemoveAt(idx);
            }
        }
    }
}
