using System.Text;
using Spectre.Console;

namespace Runner.Viz;

public static class Palette
{
    public static readonly Color Dim = new(60, 60, 60);
    public static readonly Color Faint = new(35, 35, 35);

    private static readonly Color[] HeatStops =
        [new(68, 1, 84), new(59, 82, 139), new(33, 145, 140), new(94, 201, 98), new(253, 231, 37)];

    public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";

    public static Color Lerp(Color a, Color b, double t)
    {
        t = Math.Clamp(t, 0, 1);
        return new Color((byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
    }

    /// <summary>Dark purple (0) through teal to yellow (1).</summary>
    public static Color Heat(double t)
    {
        t = Math.Clamp(t, 0, 1) * (HeatStops.Length - 1);
        var i = (int)Math.Floor(t);
        return i >= HeatStops.Length - 1 ? HeatStops[^1] : Lerp(HeatStops[i], HeatStops[i + 1], t - i);
    }

    /// <summary>The rainbow colours used by days 2 and 4 (r, o, y, g, b, v).</summary>
    public static Color Rainbow(char c) => c switch
    {
        'r' => new Color(230, 57, 70),
        'o' => new Color(244, 140, 6),
        'y' => new Color(255, 214, 10),
        'g' => new Color(56, 176, 0),
        'b' => new Color(58, 134, 255),
        'v' => new Color(155, 93, 229),
        _ => Color.Grey
    };

    public static string Paint(Color c, string text) => $"[{Hex(c)}]{text}[/]";

    /// <summary>A colour scale legend from 0 to <paramref name="max"/>.</summary>
    public static string HeatLegend(string low, string high, int steps = 16)
    {
        var sb = new StringBuilder(low).Append(' ');
        for (var i = 0; i < steps; i++) sb.Append(Paint(Heat(i / (steps - 1.0)), "█"));
        return sb.Append(' ').Append(high).ToString();
    }
}
