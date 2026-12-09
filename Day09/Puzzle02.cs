namespace Day09;

public static class Puzzle02
{
    public static long Solve(string[] input) => Puzzle01.PrintTime(Repair(input));

    /// <summary>The board with every trace filled in so all traces form one closed loop.</summary>
    public static string[] Repair(string[] input)
    {
        var loop = new Loop(input.Where(l => l.Length > 0).ToArray());
        var solved = loop.Search(loop.Start()) ?? throw new InvalidOperationException("No single loop fits this board.");
        return loop.Board(solved);
    }

    /// <summary>
    /// The board as a graph: a node per trace tile, an edge between each pair of neighbouring trace tiles.
    /// Each edge is undecided, on (the traces connect) or off. Every tile has exactly two edges on, and the
    /// on edges must form one loop through every tile.
    /// </summary>
    public sealed class Loop
    {
        public const sbyte Unknown = 0, On = 1, Off = -1;

        private readonly string[] _lines;
        private readonly int _rows, _cols;
        private readonly bool[] _open;
        private readonly int _openCount;
        public readonly (int A, int B)[] Edges;
        private readonly List<int>[] _cellEdges;

        public int Rows => _rows;
        public int Cols => _cols;

        /// <summary>Called with the edge states after each round of deductions (for the visualisation).</summary>
        public Action<sbyte[], string>? OnProgress { get; set; }

        public Loop(string[] lines)
        {
            _lines = lines;
            _rows = lines.Length;
            _cols = lines[0].Length;
            _open = new bool[_rows * _cols];
            for (var r = 0; r < _rows; r++)
            for (var c = 0; c < _cols; c++)
                if (lines[r][c] != '#') { _open[r * _cols + c] = true; _openCount++; }

            _cellEdges = Enumerable.Range(0, _rows * _cols).Select(_ => new List<int>(4)).ToArray();
            var edges = new List<(int, int)>();
            for (var r = 0; r < _rows; r++)
            for (var c = 0; c < _cols; c++)
            {
                var a = r * _cols + c;
                if (!_open[a]) continue;
                if (c + 1 < _cols && _open[a + 1]) Add(a, a + 1);
                if (r + 1 < _rows && _open[a + _cols]) Add(a, a + _cols);
            }
            Edges = edges.ToArray();

            void Add(int a, int b)
            {
                _cellEdges[a].Add(edges.Count);
                _cellEdges[b].Add(edges.Count);
                edges.Add((a, b));
            }
        }

        /// <summary>Edge states from the undamaged traces: their two connections on, the others off.</summary>
        public sbyte[] Start()
        {
            var state = new sbyte[Edges.Length];
            for (var r = 0; r < _rows; r++)
            for (var c = 0; c < _cols; c++)
            {
                var shape = Puzzle01.Shapes.IndexOf(_lines[r][c]);
                if (shape < 0) continue;
                var cell = r * _cols + c;
                var connects = Connections(shape);
                foreach (var dir in new[] { Puzzle01.Up, Puzzle01.Right, Puzzle01.Down, Puzzle01.Left })
                {
                    var edge = EdgeTowards(cell, dir);
                    var wanted = (connects & dir) != 0 ? On : Off;
                    if (edge < 0)
                    {
                        if (wanted == On) throw new InvalidOperationException($"Trace at {r},{c} points off the board or into an obstruction.");
                        continue;
                    }
                    if (state[edge] == -wanted) throw new InvalidOperationException($"Traces disagree at {r},{c}.");
                    state[edge] = wanted;
                }
            }
            return state;
        }

        /// <summary>Deduce, and when stuck guess an edge and backtrack on contradiction.</summary>
        public sbyte[]? Search(sbyte[] state)
        {
            if (!Deduce(state)) return null;
            var guess = PickUndecided(state);
            if (guess < 0) return IsSingleLoop(state) ? state : null;

            foreach (var value in new[] { On, Off })
            {
                var copy = (sbyte[])state.Clone();
                copy[guess] = value;
                OnProgress?.Invoke(copy, $"guess: edge {Describe(guess)} {(value == On ? "on" : "off")}");
                if (Search(copy) is { } solved) return solved;
            }
            return null;
        }

        /// <summary>Applies the rules until nothing changes. False on contradiction.</summary>
        public bool Deduce(sbyte[] state)
        {
            while (true)
            {
                if (!Degrees(state)) return false;
                OnProgress?.Invoke(state, "each tile has exactly two connections");
                var closed = NoSmallLoops(state);
                if (closed < 0) return false;
                if (closed > 0)
                {
                    OnProgress?.Invoke(state, $"{closed} connections ruled out: they would close a loop that misses tiles");
                    continue;
                }
                return Connected(state);
            }
        }

        // Every tile: two edges on. Two on → the rest off; only two not off → those on.
        private bool Degrees(sbyte[] state)
        {
            var queue = new Queue<int>(Enumerable.Range(0, _open.Length).Where(i => _open[i]));
            var queued = (bool[])_open.Clone();
            while (queue.TryDequeue(out var cell))
            {
                queued[cell] = false;
                int on = 0, possible = 0;
                foreach (var e in _cellEdges[cell])
                {
                    if (state[e] == On) on++;
                    if (state[e] != Off) possible++;
                }
                if (on > 2 || possible < 2) return false;

                sbyte? fill = on == 2 && possible > 2 ? Off : possible == 2 && on < 2 ? On : null;
                if (fill is not { } value) continue;
                foreach (var e in _cellEdges[cell])
                {
                    if (state[e] != Unknown) continue;
                    state[e] = value;
                    var other = Edges[e].A == cell ? Edges[e].B : Edges[e].A;
                    if (!queued[other]) { queued[other] = true; queue.Enqueue(other); }
                }
            }
            return true;
        }

        // An undecided edge joining the two ends of one chain would close a loop; unless that loop
        // would be everything, the edge must be off. Returns how many edges were turned off, or −1 if
        // a loop already closed early.
        private int NoSmallLoops(sbyte[] state)
        {
            var parent = Enumerable.Range(0, _open.Length).ToArray();
            var size = Enumerable.Repeat(1, _open.Length).ToArray();
            int Find(int x)
            {
                while (parent[x] != x) x = parent[x] = parent[parent[x]];
                return x;
            }

            var onEdges = 0;
            for (var e = 0; e < Edges.Length; e++)
            {
                if (state[e] != On) continue;
                onEdges++;
                int a = Find(Edges[e].A), b = Find(Edges[e].B);
                if (a == b)
                {
                    // A finished loop: fine only if it is the whole board.
                    if (size[a] < _openCount) return -1;
                    continue;
                }
                parent[a] = b;
                size[b] += size[a];
            }

            var changed = 0;
            for (var e = 0; e < Edges.Length; e++)
            {
                if (state[e] != Unknown) continue;
                var root = Find(Edges[e].A);
                if (root == Find(Edges[e].B) && size[root] < _openCount)
                {
                    state[e] = Off;
                    changed++;
                }
            }
            return changed;
        }

        // The loop has to visit every tile, so the edges that aren't off must still connect them all.
        private bool Connected(sbyte[] state)
        {
            var start = Array.IndexOf(_open, true);
            var seen = new bool[_open.Length];
            var stack = new Stack<int>([start]);
            seen[start] = true;
            var count = 1;
            while (stack.TryPop(out var cell))
                foreach (var e in _cellEdges[cell])
                {
                    if (state[e] == Off) continue;
                    var other = Edges[e].A == cell ? Edges[e].B : Edges[e].A;
                    if (seen[other]) continue;
                    seen[other] = true;
                    count++;
                    stack.Push(other);
                }
            return count == _openCount;
        }

        // Prefer an edge at a tile that already has one connection: only a few ways to continue there.
        private int PickUndecided(sbyte[] state)
        {
            var fallback = -1;
            for (var cell = 0; cell < _open.Length; cell++)
            {
                if (!_open[cell]) continue;
                var on = 0;
                var unknown = -1;
                foreach (var e in _cellEdges[cell])
                {
                    if (state[e] == On) on++;
                    else if (state[e] == Unknown) unknown = e;
                }
                if (unknown < 0) continue;
                if (on == 1) return unknown;
                fallback = unknown;
            }
            return fallback;
        }

        private bool IsSingleLoop(sbyte[] state) => NoSmallLoops(state) == 0 && Connected(state);

        public string[] Board(sbyte[] state)
        {
            var dirs = new int[_open.Length];
            for (var e = 0; e < Edges.Length; e++)
            {
                if (state[e] != On) continue;
                var (a, b) = Edges[e];
                if (b == a + 1) { dirs[a] |= Puzzle01.Right; dirs[b] |= Puzzle01.Left; }
                else { dirs[a] |= Puzzle01.Down; dirs[b] |= Puzzle01.Up; }
            }

            return Enumerable.Range(0, _rows).Select(r => new string(Enumerable.Range(0, _cols).Select(c =>
            {
                var cell = r * _cols + c;
                if (!_open[cell]) return '#';
                var shape = Array.FindIndex(Enumerable.Range(0, 6).ToArray(), s => Connections(s) == dirs[cell]);
                return shape < 0 ? '.' : Puzzle01.Shapes[shape];
            }).ToArray())).ToArray();
        }

        private int EdgeTowards(int cell, int dir)
        {
            int r = cell / _cols, c = cell % _cols;
            var (nr, nc) = dir switch
            {
                Puzzle01.Up => (r - 1, c), Puzzle01.Down => (r + 1, c),
                Puzzle01.Left => (r, c - 1), _ => (r, c + 1)
            };
            if (nr < 0 || nr >= _rows || nc < 0 || nc >= _cols) return -1;
            var other = nr * _cols + nc;
            return _cellEdges[cell].FirstOrDefault(e => Edges[e].A == other || Edges[e].B == other, -1);
        }

        private string Describe(int edge)
        {
            var (a, b) = Edges[edge];
            return $"({a / _cols},{a % _cols})–({b / _cols},{b % _cols})";
        }

        private static int Connections(int shape) => shape switch
        {
            0 => Puzzle01.Up | Puzzle01.Down,
            1 => Puzzle01.Left | Puzzle01.Right,
            2 => Puzzle01.Down | Puzzle01.Right,
            3 => Puzzle01.Down | Puzzle01.Left,
            4 => Puzzle01.Up | Puzzle01.Right,
            _ => Puzzle01.Up | Puzzle01.Left
        };
    }
}
