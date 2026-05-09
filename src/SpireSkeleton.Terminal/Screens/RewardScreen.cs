using SpireSkeleton.Core.Cards;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Random;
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
            $"  {AnsiColors.BrightGreen}{AsciiArt.VictoryArt}{AnsiColors.Reset}",
            "",
            $"  {AnsiColors.BrightGreen}=== VICTORY ==={AnsiColors.Reset}",
            ""
        };

        if (_cardChoices != null)
        {
            lines.Add($"  {AnsiColors.BrightWhite}Choose a card to add to your deck:{AnsiColors.Reset}");
            lines.Add("");
            for (var i = 0; i < _cardChoices.Count; i++)
            {
                lines.Add(CardWidget.RenderRow(_cardChoices[i], i + 1));
            }
            lines.Add("");
            lines.Add($"  {AnsiColors.Gray}[1-3] take card  [S] skip{AnsiColors.Reset}");
        }
        else
        {
            lines.Add($"  {AnsiColors.BrightWhite}Available rewards:{AnsiColors.Reset}");
            lines.Add("");
            for (var i = 0; i < _bundle.Rewards.Count; i++)
            {
                var reward = _bundle.Rewards[i];
                var taken = _bundle.Claimed[i];
                var prefix = taken
                    ? $"{AnsiColors.Gray}[x]"
                    : $"{AnsiColors.BrightYellow}[{i + 1}]";
                var typeLabel = reward.Type.ToString().ToUpper().PadRight(8);
                lines.Add($"  {prefix}{AnsiColors.Reset} {AnsiColors.Gray}{typeLabel}{AnsiColors.Reset} {reward.Description}");
            }
            lines.Add("");
            lines.Add($"  {AnsiColors.Gray}[1-9] claim  [Enter] continue{AnsiColors.Reset}");
        }

        _renderer.DrawFrame(lines);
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
