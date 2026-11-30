namespace Backend;

public sealed class ShortestPaths
{
    private readonly Graph<string> graph;

    private readonly Dictionary<
        string,
        Dictionary<string, int>> distances = new();

    private readonly Dictionary<
        string,
        Dictionary<string, string>> previous = new();

    public ShortestPaths(
        Graph<string> graph,
        IEnumerable<string> sources)
    {
        this.graph = graph;

        foreach (var source in sources.Distinct())
        {
            Run(source);
        }
    }

    private void Run(string source)
    {
        var dist = graph.Vertices.ToDictionary(
            vertex => vertex,
            _ => int.MaxValue);

        var prev =
            new Dictionary<string, string>();

        var queue =
            new PriorityQueue<string, int>();

        dist[source] = 0;

        queue.Enqueue(
            source,
            0);

        while (queue.TryDequeue(
                   out var current,
                   out var currentDistance))
        {
            if (currentDistance != dist[current])
            {
                continue;
            }

            foreach (var edge in graph.Neighbors(current))
            {
                int newDistance =
                    currentDistance + edge.Weight;

                if (newDistance < dist[edge.To])
                {
                    dist[edge.To] = newDistance;

                    prev[edge.To] = current;

                    queue.Enqueue(
                        edge.To,
                        newDistance);
                }
            }
        }

        distances[source] = dist;
        previous[source] = prev;
    }

    public int Distance(
        string from,
        string to)
    {
        return distances[from][to];
    }

    public List<string> Path(
        string from,
        string to)
    {
        if (Distance(from, to) == int.MaxValue)
        {
            return new List<string>();
        }

        var path =
            new List<string> { to };

        var current = to;

        while (current != from)
        {
            current =
                previous[from][current];

            path.Add(current);
        }

        path.Reverse();

        return path;
    }
}