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

    /// <summary>
    /// Every location the instructions pin down to a single whole-number point. A few locations are pinned
    /// to a half-coordinate (e.g. one end of a "between" whose midpoint is fixed); those are left out.
    /// </summary>
    public static Dictionary<string, (long X, long Y)> Locate(string[] input)
    {
        // Each pivot row is kept fully reduced: no other row mentions its pivot location.
        var pivots = new Dictionary<string, Equation>();

        foreach (var rule in ParseAll(input))
        {
            var equation = ToEquation(rule);
            foreach (var (pivot, row) in pivots)
                if (equation.Terms.ContainsKey(pivot))
                    equation = equation.Eliminate(pivot, row);

            if (equation.Terms.Count == 0)
            {
                if (equation.X != 0 || equation.Y != 0)
                    throw new InvalidOperationException($"\"{rule}\" contradicts the rules before it.");
                continue; // already implied by earlier rules
            }

            var newPivot = equation.Terms.Keys.First();
            foreach (var pivot in pivots.Keys.ToList())
                if (pivots[pivot].Terms.ContainsKey(newPivot))
                    pivots[pivot] = pivots[pivot].Eliminate(newPivot, equation);

            pivots[newPivot] = equation;
        }

        var located = new Dictionary<string, (long X, long Y)>();
        foreach (var (name, row) in pivots)
        {
            if (row.Terms.Count != 1) continue;

            var a = row.Terms[name];
            if (row.X % a == 0 && row.Y % a == 0)
                located[name] = (row.X / a, row.Y / a);
        }

        return located;
    }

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
