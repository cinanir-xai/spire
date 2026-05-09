using SpireSkeleton.Core.Map;
using SpireSkeleton.Terminal.Rendering;

namespace SpireSkeleton.Terminal.Widgets;

public static class MapWidget
{
    public static List<string> Render(GameMap map, List<MapNode> highlighted)
    {
        var lines = new List<string>();
        var width = map.Width;
        var leftPad = "        ";

        lines.Add(leftPad + new string(' ', width * 2) + AnsiColors.BrightRed + AsciiArt.MapMarkerBoss + AnsiColors.Reset + "  BOSS");
        lines.Add(leftPad + new string(' ', width * 2) + AnsiColors.Gray + "|" + AnsiColors.Reset);

        for (var floor = map.FloorCount - 1; floor >= 0; floor--)
        {
            var label = (floor + 1).ToString("D2");
            lines.Add($"  {AnsiColors.Gray}{label}.{AnsiColors.Reset}    " + BuildFloorRow(map, floor, highlighted));
            if (floor > 0)
            {
                lines.Add(leftPad + BuildEdgeRow(map, floor));
            }
        }

        lines.Add("");
        lines.Add($"  Legend: {AnsiColors.BrightRed}{AsciiArt.MapMarkerCombat}{AnsiColors.Reset} Combat   " +
                  $"{AnsiColors.BrightMagenta}{AsciiArt.MapMarkerElite}{AnsiColors.Reset} Elite   " +
                  $"{AnsiColors.BrightCyan}{AsciiArt.MapMarkerRest}{AnsiColors.Reset} Rest   " +
                  $"{AnsiColors.BrightYellow}{AsciiArt.MapMarkerShop}{AnsiColors.Reset} Shop   " +
                  $"{AnsiColors.Yellow}{AsciiArt.MapMarkerTreasure}{AnsiColors.Reset} Treasure   " +
                  $"{AnsiColors.BrightGreen}{AsciiArt.MapMarkerEvent}{AnsiColors.Reset} Event   " +
                  $"{AnsiColors.Gray}{AsciiArt.MapMarkerUnknown}{AnsiColors.Reset} Unknown   " +
                  $"{AnsiColors.BrightWhite}{AsciiArt.MapMarkerCurrent}{AnsiColors.Reset} You");
        return lines;
    }

    private static string BuildFloorRow(GameMap map, int floor, List<MapNode> highlighted)
    {
        var sb = new System.Text.StringBuilder();
        for (var col = 0; col < map.Width; col++)
        {
            var node = map.Floors[floor].FirstOrDefault(n => n.Column == col);
            if (node == null)
            {
                sb.Append("    ");
                continue;
            }
            var marker = MarkerFor(node);
            var color = ColorFor(node);
            if (node == map.CurrentNode)
            {
                sb.Append($" {AnsiColors.BgWhite}{AnsiColors.Black}{AsciiArt.MapMarkerCurrent}{AnsiColors.Reset}  ");
            }
            else if (highlighted.Contains(node))
            {
                sb.Append($" {AnsiColors.BgYellow}{AnsiColors.Black}{marker}{AnsiColors.Reset}  ");
            }
            else
            {
                var dim = node.Visited ? AnsiColors.Dim : "";
                sb.Append($" {dim}{color}{marker}{AnsiColors.Reset}  ");
            }
        }
        return sb.ToString();
    }

    private static string BuildEdgeRow(GameMap map, int floor)
    {
        var sb = new System.Text.StringBuilder();
        for (var col = 0; col < map.Width; col++)
        {
            var node = map.Floors[floor].FirstOrDefault(n => n.Column == col);
            if (node == null)
            {
                sb.Append("    ");
                continue;
            }
            var hasLeft = node.Connections.Any(c => c.Floor == floor - 1 && c.Column < col);
            var hasMid = node.Connections.Any(c => c.Floor == floor - 1 && c.Column == col);
            var hasRight = node.Connections.Any(c => c.Floor == floor - 1 && c.Column > col);
            sb.Append(AnsiColors.Gray);
            sb.Append(hasLeft ? '/' : ' ');
            sb.Append(hasMid ? '|' : ' ');
            sb.Append(hasRight ? '\\' : ' ');
            sb.Append(' ');
            sb.Append(AnsiColors.Reset);
        }
        return sb.ToString();
    }

    private static char MarkerFor(MapNode node) => node.Type switch
    {
        RoomType.Combat => AsciiArt.MapMarkerCombat,
        RoomType.Elite => AsciiArt.MapMarkerElite,
        RoomType.Boss => AsciiArt.MapMarkerBoss,
        RoomType.Rest => AsciiArt.MapMarkerRest,
        RoomType.Shop => AsciiArt.MapMarkerShop,
        RoomType.Treasure => AsciiArt.MapMarkerTreasure,
        RoomType.Event => AsciiArt.MapMarkerEvent,
        RoomType.Unknown => AsciiArt.MapMarkerUnknown,
        _ => '.'
    };

    private static string ColorFor(MapNode node) => RoomColor(node.Type);

    public static string RoomColor(RoomType type) => type switch
    {
        RoomType.Combat => AnsiColors.BrightRed,
        RoomType.Elite => AnsiColors.BrightMagenta,
        RoomType.Boss => AnsiColors.Red + AnsiColors.Bold,
        RoomType.Rest => AnsiColors.BrightCyan,
        RoomType.Shop => AnsiColors.BrightYellow,
        RoomType.Treasure => AnsiColors.Yellow,
        RoomType.Event => AnsiColors.BrightGreen,
        _ => AnsiColors.Gray
    };
}
