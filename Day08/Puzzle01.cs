using System.Text;
using System.Text.RegularExpressions;

namespace Day08;

public static partial class Puzzle01
{
    public static string Solve(string[] input)
    {
        var (seed, start, length) = Parse(input);
        return Password(seed, start, length);
    }

    public static string Password(string seed, long start, long length)
    {
        var password = new StringBuilder();
        for (var position = start; position < start + length; position++)
            password.Append(LetterAt(seed, position));
        return password.ToString();
    }

    // One copy-back: the letter at Position was appended by Step as a copy of Source.
    public sealed record Hop(long Position, long Step, long Source);

    public static char LetterAt(string seed, long position)
    {
        var hops = Chain(seed, position);
        return seed[(int)((hops.Count == 0 ? position : hops[^1].Source) - 1)];
    }

    // Follows a 1-based position in the fully extended string back to the seed, without building it.
    // Step N appends positions L0+T(N-1)+1 .. L0+T(N) (T = triangular number), and the
    // i-th of those (0-based) is a copy of position 2N-1-i. That source lies much earlier,
    // so following copies back always lands in the seed.
    public static List<Hop> Chain(string seed, long position)
    {
        long seedLength = seed.Length;
        var hops = new List<Hop>();
        while (position > seedLength)
        {
            var step = StepAppending(position - seedLength);
            var offset = position - seedLength - Triangular(step - 1) - 1;
            var source = 2 * step - 1 - offset;
            if (source >= position)
                throw new InvalidOperationException($"Seed '{seed}' is too short: step {step} copies letters that don't exist yet.");
            hops.Add(new Hop(position, step, source));
            position = source;
        }
        return hops;
    }

    // Smallest N with T(N) >= appended.
    private static long StepAppending(long appended)
    {
        var n = (long)Math.Sqrt(2.0 * appended);
        while (Triangular(n) < appended) n++;
        while (n > 1 && Triangular(n - 1) >= appended) n--;
        return n;
    }

    private static long Triangular(long n) => n * (n + 1) / 2;

    public static (string Seed, long Start, long Length) Parse(string[] input)
    {
        string? seed = null;
        long? start = null, length = null;
        foreach (var line in input.Where(l => !string.IsNullOrWhiteSpace(l)))
        {
            var match = Field().Match(line);
            if (!match.Success) throw new FormatException($"Unrecognised line: {line}");
            var value = match.Groups[2].Value.Trim();
            switch (match.Groups[1].Value.Trim().ToLowerInvariant())
            {
                case "seed": seed = value; break;
                case "password start": start = long.Parse(value); break;
                case "password length": length = long.Parse(value); break;
                default: throw new FormatException($"Unrecognised field: {line}");
            }
        }
        return (seed ?? throw new FormatException("No seed"),
                start ?? throw new FormatException("No password start"),
                length ?? throw new FormatException("No password length"));
    }

    [GeneratedRegex(@"^([^:]+):(.*)$")]
    private static partial Regex Field();
}
