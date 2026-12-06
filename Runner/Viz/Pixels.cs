using System.Text;
using Spectre.Console;

namespace Runner.Viz;

/// <summary>
/// Draws a pixel grid with half-block characters: one character cell holds two pixels stacked
/// vertically, which makes pixels roughly square and halves the height.
/// </summary>
public static class Pixels
{
    public static Markup Render(Color?[,] pixels)
    {
        int w = pixels.GetLength(0), h = pixels.GetLength(1);
        var sb = new StringBuilder();

        for (var y = 0; y < h; y += 2)
        {
            var open = "";
            for (var x = 0; x < w; x++)
            {
                var top = pixels[x, y];
                var bottom = y + 1 < h ? pixels[x, y + 1] : null;
                var (style, ch) = (top, bottom) switch
                {
                    (null, null) => ("", ' '),
                    ({ } t, null) => (Palette.Hex(t), '▀'),
                    (null, { } b) => (Palette.Hex(b), '▄'),
                    ({ } t, { } b) => ($"{Palette.Hex(t)} on {Palette.Hex(b)}", '▀')
                };

                if (style != open)
                {
                    if (open.Length > 0) sb.Append("[/]");
                    if (style.Length > 0) sb.Append('[').Append(style).Append(']');
                    open = style;
                }

                sb.Append(ch);
            }

            if (open.Length > 0) sb.Append("[/]");
            if (y + 2 < h) sb.Append('\n');
        }

        return new Markup(sb.ToString());
    }
}
