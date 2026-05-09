using SpireSkeleton.Core.Entities;
using SpireSkeleton.Core.Game;
using SpireSkeleton.Core.Map;
using SpireSkeleton.Core.Random;
using SpireSkeleton.Terminal.Rendering;
using SpireSkeleton.Terminal.Widgets;

namespace SpireSkeleton.Terminal.Screens;

public class MapScreen : IScreen
{
    private readonly ConsoleRenderer _renderer;
    private readonly RunContext _run;
    public bool ShouldExit { get; private set; }
    public IScreen? NextScreen { get; private set; }

    public MapScreen(ConsoleRenderer renderer, RunContext run)
    {
        _renderer = renderer;
        _run = run;
    }

    public void Render()
    {
        var lines = new List<string>
        {
            "",
            ConsoleRenderer.Center($"{AnsiColors.BrightYellow}═══ THE SPIRE — Act {_run.Act}, Floor {_run.Floor} ═══{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth),
            "",
            $"  {AnsiColors.BrightWhite}{_run.Player.Class}{AnsiColors.Reset}   {HealthBar.RenderCompact(_run.Player.CurrentHp, _run.Player.MaxHp)}   {AnsiColors.BrightYellow}${_run.Player.Gold}{AnsiColors.Reset}",
            $"  Relics: {RelicsWidget.Render(_run.Player.Relics)}",
            "",
        };
        var available = _run.Map.AvailableMoves().ToList();
        var mapLines = MapWidget.Render(_run.Map, available);
        lines.AddRange(mapLines);
        lines.Add("");
        if (available.Any())
        {
            lines.Add($"  {AnsiColors.BrightWhite}Choose your next destination:{AnsiColors.Reset}");
            for (var i = 0; i < available.Count; i++)
            {
                var node = available[i];
                lines.Add($"   {AnsiColors.BrightYellow}[{i + 1}]{AnsiColors.Reset} Floor {node.Floor + 1}, Col {node.Column}: {MapWidget.RoomColor(node.Type)}{node.Type}{AnsiColors.Reset}");
            }
        }
        else
        {
            lines.Add($"  {AnsiColors.BrightRed}No further moves available.{AnsiColors.Reset}");
        }
        lines.Add("");
        lines.Add(ConsoleRenderer.Center($"{AnsiColors.Gray}Press 1-9 to choose · ESC for menu{AnsiColors.Reset}", ConsoleRenderer.ScreenWidth));
        _renderer.DrawFrame(lines);
    }

    public void HandleInput(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            ShouldExit = true;
            NextScreen = new MainMenuScreen(_renderer);
            return;
        }
        if (char.IsDigit(key.KeyChar))
        {
            var idx = key.KeyChar - '1';
            var avail = _run.Map.AvailableMoves().ToList();
            if (idx < 0 || idx >= avail.Count) return;
            var target = avail[idx];
            _run.Map.MoveTo(target);
            _run.Floor = target.Floor + 1;
            _run.Player.Floor = _run.Floor;
            EnterRoom(target);
        }
    }

    private void EnterRoom(MapNode node)
    {
        ShouldExit = true;
        switch (node.Type)
        {
            case RoomType.Combat:
                NextScreen = StartCombat(EncounterTier.Normal, false, false);
                break;
            case RoomType.Elite:
                NextScreen = StartCombat(EncounterTier.Elite, false, true);
                break;
            case RoomType.Boss:
                NextScreen = StartCombat(EncounterTier.Boss, true, false);
                break;
            case RoomType.Rest:
                NextScreen = new RestScreen(_renderer, _run);
                break;
            case RoomType.Shop:
                NextScreen = new ShopScreen(_renderer, _run);
                break;
            case RoomType.Treasure:
                NextScreen = new TreasureScreen(_renderer, _run);
                break;
            case RoomType.Event:
                NextScreen = new EventScreen(_renderer, _run);
                break;
            case RoomType.Unknown:
                NextScreen = StartCombat(EncounterTier.Normal, false, false);
                break;
            default:
                NextScreen = new MainMenuScreen(_renderer);
                break;
        }
    }

    private CombatScreen StartCombat(EncounterTier tier, bool isBoss, bool isElite)
    {
        var enemies = EnemyLibrary.CreateEncounter(tier, _run.Rng);
        return new CombatScreen(_renderer, _run, enemies, isBoss, isElite);
    }
}
