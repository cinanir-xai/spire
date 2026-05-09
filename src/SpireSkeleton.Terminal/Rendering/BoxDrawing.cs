using System.Text;

namespace SpireSkeleton.Terminal.Rendering;

public static class BoxDrawing
{
    private const char Esc = (char)0x1b;

    public static string StripAnsi(string text)
    {
        var sb = new StringBuilder();
        var i = 0;
        while (i < text.Length)
        {
            if (text[i] == Esc && i + 1 < text.Length && text[i + 1] == '[')
            {
                i += 2;
                while (i < text.Length && !char.IsLetter(text[i])) i++;
                if (i < text.Length) i++;
                continue;
            }
            sb.Append(text[i]);
            i++;
        }
        return sb.ToString();
    }

    public static string PadVisible(string content, int width)
    {
        var visible = StripAnsi(content).Length;
        return content + new string(' ', Math.Max(0, width - visible));
    }
}
