using System.Numerics;
using System.Text.RegularExpressions;

namespace Day05;

/// <summary>
/// Sums every distinct value the fancy microwave can show after at most three button presses.
/// </summary>
/// <remarks>
/// Breadth-first over the set of reachable values: start from {0} and, three times, add every
/// button applied to every value seen so far. Values are BigInteger because appends and
/// multiplications grow fast. Replacements work on the decimal string and can leave leading
/// zeros ("10" with [1->0] gives "00"), which parse back to a plain number.
/// </remarks>
public static partial class Puzzle01
{
    public static long Solve(string[] input) => (long)Reachable(ParseButtons(input), 3).Aggregate(BigInteger.Zero, (a, b) => a + b);

    public static HashSet<BigInteger> Reachable(IReadOnlyList<Func<BigInteger, BigInteger>> buttons, int presses)
    {
        var seen = new HashSet<BigInteger> { 0 };
        var frontier = new HashSet<BigInteger> { 0 };
        for (var i = 0; i < presses; i++)
        {
            var next = new HashSet<BigInteger>();
            foreach (var value in frontier)
            foreach (var button in buttons)
            {
                var result = button(value);
                if (seen.Add(result)) next.Add(result);
            }

            frontier = next;
        }

        return seen;
    }

    public static List<Func<BigInteger, BigInteger>> ParseButtons(string[] input) =>
        input.SelectMany(line => ButtonRegex().Matches(line)).Select(m => Parse(m.Groups[1].Value)).ToList();

    private static Func<BigInteger, BigInteger> Parse(string label)
    {
        if (label == "oct") return v => BigInteger.Parse(ToOctal(v));
        if (label == "bksp") return v => v / 10;
        if (label[0] == '*') { var a = BigInteger.Parse(label[1..]); return v => v * a; }
        if (label[0] == '/') { var a = BigInteger.Parse(label[1..]); return v => v / a; }

        var arrow = label.IndexOf("->", StringComparison.Ordinal);
        if (arrow >= 0)
        {
            var from = label[..arrow];
            var to = label[(arrow + 2)..];
            return v => BigInteger.Parse(v.ToString().Replace(from, to));
        }

        var digits = BigInteger.Parse(label).ToString();
        return v => v.IsZero ? BigInteger.Parse(digits) : BigInteger.Parse(v.ToString() + digits);
    }

    private static string ToOctal(BigInteger v)
    {
        if (v.IsZero) return "0";
        var digits = new List<char>();
        while (v > 0)
        {
            digits.Add((char)('0' + (int)(v % 8)));
            v /= 8;
        }

        digits.Reverse();
        return new string(digits.ToArray());
    }

    [GeneratedRegex(@"\[([^\]]+)\]")]
    private static partial Regex ButtonRegex();
}
