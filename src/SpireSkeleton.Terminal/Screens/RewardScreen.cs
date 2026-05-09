using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Rewards;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class RewardScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    private readonly RewardBundle _bundle;
    private List<Card>? _cardChoices;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public RewardScreen(ConsoleRenderer renderer, RunContext run, bool isBoss, bool isElite)
    {
        _renderer = renderer;
        _run = run;
        _run.State = RunState.Reward;
        var generator = new RewardGenerator(run.Rng);
        _bundle = generator.GenerateForCombat(isElite, isBoss);
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightGreen}{AsciiArt.VictoryBanner}{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            ""
        };

        if (_cardChoices != null)
        {
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.BrightWhite}Choose a card to add to your deck:{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
            lines.Add("");
            var rows = _cardChoices.Select((c, i) => CardWidget.Render(c, true, i + 1)).ToList();
            lines.AddRange(StackRow(rows));
            lines.Add("");
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}Press 1-3 to take · S to skip{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }
        else
        {
            lines.Add($"  {AnsiColors.BrightWhite}Available rewards:{AnsiColors.Reset}");
            lines.Add("");
            for (var i = 0; i < _bundle.Rewards.Count; i++)
            {
                var reward = _bundle.Rewards[i];
                var taken = _bundle.Claimed[i];
                var prefix = taken ? $"{AnsiColors.Gray}[x]" : $"{AnsiColors.BrightYellow}[{i + 1}]";
                var icon = reward.Type switch
                {
                    RewardType.Gold => $"{AnsiColors.BrightYellow}${AnsiColors.Reset}",
                    RewardType.Card => $"{AnsiColors.BrightCyan}♠{AnsiColors.Reset}",
                    RewardType.Relic => $"{AnsiColors.BrightYellow}◈{AnsiColors.Reset}",
                    RewardType.Potion => $"{AnsiColors.BrightGreen}⚗{AnsiColors.Reset}",
                    _ => "·"
                };
                lines.Add($"  {prefix}{AnsiColors.Reset} {icon} {reward.Description}");
            }
            lines.Add("");
            lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}Press 1-9 to claim · ENTER to continue{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        }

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
        if (_cardChoices != null)
        {
            if (char.IsDigit(key.KeyChar))
            {
                var idx = key.KeyChar - '1';
                if (idx >= 0 && idx < _cardChoices.Count)
                {
                    _run.Player.MasterDeck.Add(_cardChoices[idx]);
                    _cardChoices = null;
                }
            }
            else if (key.Key == ConsoleKey.S)
            {
                _cardChoices = null;
            }
            return;
        }

        if (char.IsDigit(key.KeyChar))
        {
            var idx = key.KeyChar - '1';
            if (idx < 0 || idx >= _bundle.Rewards.Count) return;
            if (_bundle.Claimed[idx]) return;

            var reward = _bundle.Rewards[idx];
            switch (reward.Type)
            {
                case RewardType.Gold:
                    _run.Player.Gold += reward.GoldAmount;
                    _bundle.Claim(idx);
                    break;
                case RewardType.Card:
                    _cardChoices = reward.CardChoices ?? new List<Card>();
                    _bundle.Claim(idx);
                    break;
                case RewardType.Relic:
                    if (reward.Relic != null)
                    {
                        _run.Player.Relics.Add(reward.Relic);
                        reward.Relic.Subscribe(_run.Events, _run);
                    }
                    _bundle.Claim(idx);
                    break;
            }
        }
        else if (key.Key == ConsoleKey.Enter)
        {
            ShouldExit = true;
            NextScreen = new MapScreen(_renderer, _run);
        }
    }
}
