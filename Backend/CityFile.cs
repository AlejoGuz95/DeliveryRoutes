namespace Backend;

public static class CityFile
{
    public static Graph<string> Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"No existe el archivo del mapa: {path}");
        }

        var graph = new Graph<string>();

        var streets = new HashSet<string>(
            StringComparer.Ordinal);

        int lineNumber = 0;

        foreach (var raw in File.ReadLines(path))
        {
            lineNumber++;

            var line = raw.Trim();

            if (line.Length == 0 ||
                line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split(
                ',',
                StringSplitOptions.TrimEntries);

            if (parts.Length != 4)
            {
                throw new FormatException(
                    $"city.txt, línea {lineNumber}: se esperaban 4 campos.");
            }

            var from = parts[0];
            var to = parts[1];

            if (from.Length == 0 ||
                to.Length == 0 ||
                from == to)
            {
                throw new FormatException(
                    $"city.txt, línea {lineNumber}: ubicaciones inválidas.");
            }

            if (!int.TryParse(parts[2], out int distance)
                || distance <= 0)
            {
                throw new FormatException(
                    $"city.txt, línea {lineNumber}: distancia inválida.");
            }

            bool twoWay = parts[3].Equals(
                "TwoWay",
                StringComparison.OrdinalIgnoreCase);

            bool oneWay = parts[3].Equals(
                "OneWay",
                StringComparison.OrdinalIgnoreCase);

            if (!twoWay && !oneWay)
            {
                throw new FormatException(
                    $"city.txt, línea {lineNumber}: " +
                    "el sentido debe ser TwoWay u OneWay.");
            }

            string key =
                string.CompareOrdinal(from, to) < 0
                    ? $"{from}|{to}"
                    : $"{to}|{from}";

            if (!streets.Add(key))
            {
                throw new FormatException(
                    $"city.txt, línea {lineNumber}: " +
                    $"la calle {from}-{to} está repetida.");
            }

            graph.AddEdge(
                from,
                to,
                distance);

            if (twoWay)
            {
                graph.AddEdge(
                    to,
                    from,
                    distance);
            }
            else
            {
                graph.OneWayStreetCount++;
            }

            graph.StreetCount++;
        }

        if (graph.Vertices.Count == 0)
        {
            throw new FormatException(
                "El mapa está vacío.");
        }

        return graph;
    }
}