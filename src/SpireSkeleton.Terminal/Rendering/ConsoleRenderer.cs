using System.Text;

namespace SpireSkeleton.Terminal.Rendering;

public class ConsoleRenderer
{
    public const int ScreenWidth = 110;
    public const int ScreenHeight = 36;

    public void Clear()
    {
        System.Console.Write(AnsiColors.ClearScreen);
        System.Console.Write(AnsiColors.HideCursor);
    }

    public void RestoreCursor()
    {
        System.Console.Write(AnsiColors.ShowCursor);
        System.Console.Write(AnsiColors.Reset);
    }

    public void WriteLine(string text)
    {
        System.Console.WriteLine(text);
    }

    public void Write(string text)
    {
        System.Console.Write(text);
    }

    public void WriteAt(int row, int col, string text)
    {
        System.Console.Write(AnsiColors.Move(row, col));
        System.Console.Write(text);
    }

    public void DrawFrame(IEnumerable<string> lines)
    {
        Clear();
        var output = new StringBuilder();
        foreach (var line in lines)
        {
            output.AppendLine(line);
        }
        System.Console.Write(output.ToString());
    }

    public static List<string> CenterBlock(IEnumerable<string> lines, int width)
    {
        var arr = lines.ToList();
        var result = new List<string>();
        foreach (var line in arr)
        {
            var visible = BoxDrawing.StripAnsi(line).Length;
            var pad = Math.Max(0, (width - visible) / 2);
            result.Add(new string(' ', pad) + line);
        }
        return result;
    }

    public static string Center(string text, int width)
    {
        var visible = BoxDrawing.StripAnsi(text).Length;
        var pad = Math.Max(0, (width - visible) / 2);
        return new string(' ', pad) + text;
    }

    public static List<string> SideBySide(List<string> left, List<string> right, int gap = 4)
    {
        var max = Math.Max(left.Count, right.Count);
        var maxLeftWidth = left.Max(l => BoxDrawing.StripAnsi(l).Length);
        var result = new List<string>();
        for (var i = 0; i < max; i++)
        {
            var l = i < left.Count ? left[i] : string.Empty;
            var r = i < right.Count ? right[i] : string.Empty;
            var lWidth = BoxDrawing.StripAnsi(l).Length;
            var pad = Math.Max(0, maxLeftWidth - lWidth) + gap;
            result.Add(l + new string(' ', pad) + r);
        }
        return result;
    }

    public static List<string> StackVertically(params List<string>[] blocks)
    {
        var result = new List<string>();
        foreach (var block in blocks) result.AddRange(block);
        return result;
    }
}
