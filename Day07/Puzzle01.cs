using System.Text.RegularExpressions;

namespace Day07;

/// <summary>
/// Follows the shovel location instructions to find the SHOVEL's coordinates.
/// </summary>
/// <remarks>
/// A location can be described by more than one rule, and some rules refer to each other in cycles,
/// so the rules aren't resolved recursively. Instead, every rule whose inputs are all known is applied,
/// over and over, until nothing new gets placed (each pass places at least one location, so this ends).
/// A location placed twice must land on the same spot both times, or the instructions contradict each other.
/// </remarks>
public static partial class Puzzle01
{
    public static string Solve(string[] input)
    {
        var known = Locate(input);
        if (!known.TryGetValue("SHOVEL", out var shovel))
            throw new InvalidOperationException("The instructions never pin down the SHOVEL.");

        return $"{shovel.X},{shovel.Y}";
    }

    /// <summary>A location and the rule that placed it; <see cref="Pass"/> counts from 1.</summary>
    public sealed record Placement(string Name, long X, long Y, string Instruction, string[] Inputs, int Pass);

    public static Dictionary<string, (long X, long Y)> Locate(string[] input) =>
        Trace(input).ToDictionary(p => p.Name, p => (p.X, p.Y));

    /// <summary>Every location that can be placed, in the order the forward passes place it.</summary>
    public static List<Placement> Trace(string[] input)
    {
        var rules = ParseAll(input);
        var known = new Dictionary<string, (long X, long Y)>();
        var placements = new List<Placement>();

        var pass = 0;
        bool progress;
        do
        {
            progress = false;
            pass++;
            foreach (var rule in rules)
            {
                if (Apply(rule, known) is not { } position) continue;

                if (known.TryGetValue(rule.Name, out var existing))
                {
                    if (existing != position)
                        throw new InvalidOperationException(
                            $"{rule.Name} is placed at both {existing} and {position}.");
                    continue;
                }

                known[rule.Name] = position;
                placements.Add(new Placement(rule.Name, position.X, position.Y, rule.Text, Inputs(rule), pass));
                progress = true;
            }
        } while (progress);

        return placements;
    }

    private static string[] Inputs(Rule rule) => rule switch
    {
        Offset o => [o.From],
        Between b => [b.First, b.Second],
        _ => []
    };

    /// <summary>The position a rule gives, or null while a location it refers to is still unknown.</summary>
    private static (long X, long Y)? Apply(Rule rule, Dictionary<string, (long X, long Y)> known) => rule switch
    {
        At at => (at.X, at.Y),
        Offset o when known.TryGetValue(o.From, out var from) => (from.X + o.Dx, from.Y + o.Dy),
        Between b when known.TryGetValue(b.First, out var p) && known.TryGetValue(b.Second, out var q) =>
            (Half(p.X + q.X, rule), Half(p.Y + q.Y, rule)),
        _ => null
    };

    private static long Half(long sum, Rule rule) =>
        sum % 2 == 0 ? sum / 2 : throw new InvalidOperationException($"{rule.Name} has no whole-number midpoint.");

    internal static List<Rule> ParseAll(string[] input) => input.Where(line => line.Length > 0).Select(Parse).ToList();

    private static Rule Parse(string line)
    {
        if (AtPattern().Match(line) is { Success: true } at)
            return new At(at.Groups[1].Value, long.Parse(at.Groups[2].Value), long.Parse(at.Groups[3].Value)) { Text = line };
        if (OffsetPattern().Match(line) is { Success: true } o)
            return new Offset(o.Groups[1].Value, long.Parse(o.Groups[2].Value), long.Parse(o.Groups[3].Value), o.Groups[4].Value) { Text = line };
        if (BetweenPattern().Match(line) is { Success: true } b)
            return new Between(b.Groups[1].Value, b.Groups[2].Value, b.Groups[3].Value) { Text = line };

        throw new FormatException($"Unrecognised instruction: {line}");
    }

    internal abstract record Rule(string Name)
    {
        /// <summary>The instruction as written in the input.</summary>
        public string Text { get; init; } = "";
    }

    internal sealed record At(string Name, long X, long Y) : Rule(Name);
    internal sealed record Offset(string Name, long Dx, long Dy, string From) : Rule(Name);
    internal sealed record Between(string Name, string First, string Second) : Rule(Name);

    [GeneratedRegex(@"^(\w+) is at (-?\d+),(-?\d+)$")]
    private static partial Regex AtPattern();

    [GeneratedRegex(@"^(\w+) is ([+-]\d+),([+-]\d+) from (\w+)$")]
    private static partial Regex OffsetPattern();

    [GeneratedRegex(@"^(\w+) is between (\w+) and (\w+)$")]
    private static partial Regex BetweenPattern();
}
