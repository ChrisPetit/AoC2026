namespace Day06;

/// <summary>
/// Finds the light in the exact middle of the square grid described by the wiring manual.
/// </summary>
/// <remarks>
/// In a square grid, every light on the outer ring has fewer than 4 neighbours and every inner light
/// has exactly 4. Removing the ring leaves a smaller square grid with the same property, so peeling
/// rings until one light remains finds the middle (the grid side must be odd for a middle to exist).
/// </remarks>
public static class Puzzle01
{
    public static long Solve(string[] input)
    {
        var graph = ParseGraph(input);
        while (graph.Count > 1)
        {
            var ring = graph.Where(kv => kv.Value.Count < 4).Select(kv => kv.Key).ToList();
            if (ring.Count == 0 || ring.Count == graph.Count)
                throw new InvalidOperationException($"No single middle light; {graph.Count} lights left.");

            foreach (var light in ring)
            {
                foreach (var neighbour in graph[light]) graph[neighbour].Remove(light);
                graph.Remove(light);
            }
        }

        return graph.Keys.Single();
    }

    public static Dictionary<long, HashSet<long>> ParseGraph(string[] input)
    {
        var graph = new Dictionary<long, HashSet<long>>();
        foreach (var line in input.Where(l => l.Trim().Length > 0))
        {
            var parts = line.Split('-', 2);
            var light = long.Parse(parts[0]);
            Neighbours(light);
            foreach (var other in parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(long.Parse))
            {
                Neighbours(light).Add(other);
                Neighbours(other).Add(light);
            }
        }

        return graph;

        HashSet<long> Neighbours(long id) =>
            graph.TryGetValue(id, out var set) ? set : graph[id] = [];
    }
}
