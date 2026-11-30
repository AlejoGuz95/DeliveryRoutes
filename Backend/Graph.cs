namespace Backend;

public sealed class Graph<T>
    where T : notnull
{
    private readonly Dictionary<T, List<Edge<T>>> adjacency = new();

    public IReadOnlyCollection<T> Vertices
        => adjacency.Keys;

    public int StreetCount { get; internal set; }

    public int OneWayStreetCount { get; internal set; }

    public void AddVertex(T value)
    {
        if (!adjacency.ContainsKey(value))
        {
            adjacency[value] = new List<Edge<T>>();
        }
    }

    public void AddEdge(
        T from,
        T to,
        int weight)
    {
        AddVertex(from);
        AddVertex(to);

        adjacency[from].Add(
            new Edge<T>(to, weight));
    }

    public IReadOnlyList<Edge<T>> Neighbors(T value)
    {
        if (adjacency.TryGetValue(value, out var edges))
        {
            return edges;
        }

        return Array.Empty<Edge<T>>();
    }

    public bool Contains(T value)
    {
        return adjacency.ContainsKey(value);
    }
}