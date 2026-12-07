using static Day07.Puzzle01;

namespace Day07;

/// <summary>
/// Finds the location named X by solving all the instructions together as a linear system.
/// </summary>
/// <remarks>
/// X lies between two locations that no rule describes; they're only pinned down by combining rules.
/// For example "BH is -17,+197 from TPFFCN" and "BH is -17,+197 from CHDVH" together say CHDVH = TPFFCN,
/// which no single rule, read forwards or backwards, reveals.
///
/// So every rule becomes an equation over the unknown positions, the same for both axes:
///   "N is at x,y"          N = (x, y)
///   "N is dx,dy from F"    N - F = (dx, dy)
///   "N is between A and B" 2N - A - B = 0
/// and the system is reduced by Gaussian elimination with whole-number rows (each row divided by the gcd of
/// its terms, so nothing grows and no fractions appear). A location is pinned down exactly when its reduced
/// row mentions no other location.
/// </remarks>
public static class Puzzle02
{
    public static string Solve(string[] input)
    {
        if (!Locate(input).TryGetValue("X", out var x))
            throw new InvalidOperationException("The instructions never pin X down to a whole-number point.");

        return $"{x.X},{x.Y}";
    }

    /// <summary>A location pinned to (<see cref="X"/>, <see cref="Y"/>) / <see cref="Denominator"/>.</summary>
    public sealed record Pin(string Name, long X, long Y, long Denominator)
    {
        public bool IsWhole => X % Denominator == 0 && Y % Denominator == 0;
    }

    /// <summary>What adding one rule to the system pinned down (often nothing).</summary>
    public sealed record Step(int RuleNumber, string Instruction, List<Pin> Pinned);

    /// <summary>
    /// Every location the instructions pin down to a single whole-number point. A few locations are pinned
    /// to a half-coordinate (e.g. one end of a "between" whose midpoint is fixed); those are left out.
    /// </summary>
    public static Dictionary<string, (long X, long Y)> Locate(string[] input) =>
        Steps(input).SelectMany(s => s.Pinned).Where(p => p.IsWhole)
            .ToDictionary(p => p.Name, p => (p.X / p.Denominator, p.Y / p.Denominator));

    /// <summary>Adds the rules to the system one at a time, reporting the locations each one pins down.</summary>
    public static IEnumerable<Step> Steps(string[] input)
    {
        // Each pivot row is kept fully reduced: no other row mentions its pivot location.
        var pivots = new Dictionary<string, Equation>();
        var number = 0;

        foreach (var rule in ParseAll(input))
        {
            number++;
            var pinned = new List<Pin>();
            var equation = ToEquation(rule);
            foreach (var (pivot, row) in pivots)
                if (equation.Terms.ContainsKey(pivot))
                    equation = equation.Eliminate(pivot, row);

            if (equation.Terms.Count == 0)
            {
                if (equation.X != 0 || equation.Y != 0)
                    throw new InvalidOperationException($"\"{rule.Text}\" contradicts the rules before it.");
                yield return new Step(number, rule.Text, pinned); // already implied by earlier rules
                continue;
            }

            // A row that already pins its location has no other terms, so it never changes here.
            var newPivot = equation.Terms.Keys.First();
            foreach (var pivot in pivots.Keys.ToList())
            {
                if (!pivots[pivot].Terms.ContainsKey(newPivot)) continue;
                pivots[pivot] = pivots[pivot].Eliminate(newPivot, equation);
                if (pivots[pivot].Terms.Count == 1) pinned.Add(PinOf(pivot, pivots[pivot]));
            }

            pivots[newPivot] = equation;
            if (equation.Terms.Count == 1) pinned.Add(PinOf(newPivot, equation));
            yield return new Step(number, rule.Text, pinned);
        }
    }

    private static Pin PinOf(string name, Equation row) => new(name, row.X, row.Y, row.Terms[name]);

    private static Equation ToEquation(Rule rule) => rule switch
    {
        At at => Equation.Of(at.X, at.Y, (at.Name, 1)),
        Offset o => Equation.Of(o.Dx, o.Dy, (o.Name, 1), (o.From, -1)),
        Between b => Equation.Of(0, 0, (b.Name, 2), (b.First, -1), (b.Second, -1)),
        _ => throw new ArgumentOutOfRangeException(nameof(rule))
    };

    /// <summary>Σ coefficient·position = (X, Y), with no zero coefficients stored.</summary>
    private sealed record Equation(Dictionary<string, long> Terms, long X, long Y)
    {
        public static Equation Of(long x, long y, params (string Name, long Coefficient)[] terms)
        {
            var sum = new Dictionary<string, long>();
            foreach (var (name, c) in terms) AddTerm(sum, name, c);
            return new Equation(sum, x, y);
        }

        /// <summary>Cancels <paramref name="pivot"/> out of this equation using <paramref name="row"/>.</summary>
        public Equation Eliminate(string pivot, Equation row)
        {
            long a = row.Terms[pivot], k = Terms[pivot];

            var terms = new Dictionary<string, long>();
            foreach (var (name, c) in Terms) AddTerm(terms, name, a * c);
            foreach (var (name, c) in row.Terms) AddTerm(terms, name, -k * c);

            return Normalised(terms, a * X - k * row.X, a * Y - k * row.Y);
        }

        private static Equation Normalised(Dictionary<string, long> terms, long x, long y)
        {
            var g = terms.Values.Aggregate(Gcd(x, y), Gcd);
            if (g == 0) return new Equation(terms, x, y);
            if (terms.Count > 0 && terms.First().Value < 0) g = -g;

            return new Equation(terms.ToDictionary(t => t.Key, t => t.Value / g), x / g, y / g);
        }

        private static void AddTerm(Dictionary<string, long> terms, string name, long c)
        {
            var total = terms.GetValueOrDefault(name) + c;
            if (total == 0) terms.Remove(name);
            else terms[name] = total;
        }

        private static long Gcd(long a, long b)
        {
            (a, b) = (Math.Abs(a), Math.Abs(b));
            while (b != 0) (a, b) = (b, a % b);
            return a;
        }
    }
}
