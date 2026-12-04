namespace Day04;

/// <summary>
/// Sums, over all barcodes, the length of the shortest instruction list that reprints the barcode.
/// </summary>
/// <remarks>
/// An instruction list of length p prints position i with instruction i mod p. So p works exactly
/// when, for every residue r, all known colors at positions r, r + p, r + 2p, ... are the same
/// ('?' matches anything). The answer for a barcode is the smallest such p; p = length always works.
/// </remarks>
public static class Puzzle01
{
    public static long Solve(string[] input) =>
        input.Where(line => line.Length > 0).Sum(line => (long)ShortestPeriod(line));

    public static int ShortestPeriod(string barcode)
    {
        for (var p = 1; p < barcode.Length; p++)
            if (Fits(barcode, p))
                return p;

        return barcode.Length;
    }

    private static bool Fits(string barcode, int p)
    {
        for (var r = 0; r < p; r++)
        {
            var color = '?';
            for (var i = r; i < barcode.Length; i += p)
            {
                if (barcode[i] == '?') continue;
                if (color == '?') color = barcode[i];
                else if (color != barcode[i]) return false;
            }
        }

        return true;
    }
}
