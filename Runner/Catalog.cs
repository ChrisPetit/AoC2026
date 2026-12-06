using System.Reflection;
using System.Text.RegularExpressions;
using Runner.Viz;

namespace Runner;

public sealed record Part(int Number, MethodInfo? Solve)
{
    public bool Implemented => Solve is not null && !Catalog.IsStub(Solve);
}

public sealed record PuzzleDay(int Number, Part[] Parts, IVisualization? Visualization)
{
    public IEnumerable<Part> Implemented => Parts.Where(p => p.Implemented);
}

/// <summary>
/// Finds the solved puzzles. Every DayXX project is referenced by a wildcard in Runner.csproj, so
/// its DayXX.dll lands next to the runner; each one is inspected for DayXX.Puzzle01/02.Solve(string[]).
/// </summary>
public static partial class Catalog
{
    public static List<PuzzleDay> Discover()
    {
        var visualizations = typeof(Catalog).Assembly.GetTypes()
            .Where(t => typeof(IVisualization).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false })
            .Select(t => (IVisualization)Activator.CreateInstance(t)!)
            .ToDictionary(v => v.Day);

        var days = new List<PuzzleDay>();
        foreach (var path in Directory.GetFiles(AppContext.BaseDirectory, "Day*.dll"))
        {
            var match = DayAssembly().Match(Path.GetFileName(path));
            if (!match.Success) continue;

            var number = int.Parse(match.Groups[1].Value);
            var assembly = Assembly.Load(AssemblyName.GetAssemblyName(path));
            var parts = new[] { 1, 2 }
                .Select(p => new Part(p, assembly.GetType($"Day{number:00}.Puzzle0{p}")
                    ?.GetMethod("Solve", BindingFlags.Public | BindingFlags.Static, [typeof(string[])])))
                .ToArray();

            days.Add(new PuzzleDay(number, parts, visualizations.GetValueOrDefault(number)));
        }

        return days.Where(d => d.Implemented.Any()).OrderBy(d => d.Number).ToList();
    }

    /// <summary>
    /// A part counts as not implemented when its Solve body is only <c>throw new NotImplementedException()</c>
    /// (the convention for new-day stubs) or the older stub <c>return 0;</c>. Checked from the IL so nothing has to run.
    /// </summary>
    public static bool IsStub(MethodInfo method)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray();
        if (il is null || Opcodes(il) is not { } ops) return false;

        // "return 0;" as a long: ldc.i4.0; conv.i8; ret (debug builds add stloc.0; br.s; ldloc.0 before ret).
        string[] returnZero = ["ldc.i4.0", "conv.i8", "ret"];
        if (ops.Select(o => o.Name).Where(n => n is not ("stloc.0" or "br.s" or "ldloc.0")).SequenceEqual(returnZero)) return true;

        if (ops is not [("newobj", var token), ("throw", _)]) return false;
        try
        {
            return method.Module.ResolveMethod(token)?.DeclaringType == typeof(NotImplementedException);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    /// <summary>Decodes the few opcodes a stub can contain (nops dropped); null if anything else appears.</summary>
    private static List<(string Name, int Operand)>? Opcodes(byte[] il)
    {
        var ops = new List<(string, int)>();
        for (var i = 0; i < il.Length;)
        {
            switch (il[i])
            {
                case 0x00: i++; break; // nop
                case 0x16: ops.Add(("ldc.i4.0", 0)); i++; break;
                case 0x6A: ops.Add(("conv.i8", 0)); i++; break;
                case 0x0A: ops.Add(("stloc.0", 0)); i++; break;
                case 0x06: ops.Add(("ldloc.0", 0)); i++; break;
                case 0x2A: ops.Add(("ret", 0)); i++; break;
                case 0x7A: ops.Add(("throw", 0)); i++; break;
                case 0x2B when i + 1 < il.Length: ops.Add(("br.s", il[i + 1])); i += 2; break;
                case 0x73 when i + 4 < il.Length: ops.Add(("newobj", BitConverter.ToInt32(il, i + 1))); i += 5; break;
                default: return null;
            }
        }

        return ops;
    }

    [GeneratedRegex(@"^Day(\d{2})\.dll$")]
    private static partial Regex DayAssembly();
}
