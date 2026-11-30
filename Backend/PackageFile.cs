namespace Backend;

public static class PackageFile
{
    private sealed class Draft
    {
        public string? Pickup;
        public string? Delivery;
    }

    public static List<Package> Load(
        string path,
        Graph<string> city)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"No existe el archivo de paquetes: {path}");
        }

        var drafts =
            new Dictionary<int, Draft>();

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

            if (parts.Length != 3)
            {
                throw new FormatException(
                    $"packages.txt, línea {lineNumber}: " +
                    "se esperaban 3 campos.");
            }

            var location = parts[0];

            if (!city.Contains(location))
            {
                throw new FormatException(
                    $"packages.txt, línea {lineNumber}: " +
                    $"la ubicación {location} no existe.");
            }

            if (!int.TryParse(parts[2], out int id)
                || id <= 0)
            {
                throw new FormatException(
                    $"packages.txt, línea {lineNumber}: " +
                    "paquete inválido.");
            }

            if (!drafts.TryGetValue(id, out var draft))
            {
                draft = new Draft();
                drafts[id] = draft;
            }

            if (parts[1].Equals(
                    "Pickup",
                    StringComparison.OrdinalIgnoreCase))
            {
                if (draft.Pickup != null)
                {
                    throw new FormatException(
                        $"Recogida duplicada del paquete {id}.");
                }

                draft.Pickup = location;
            }
            else if (parts[1].Equals(
                         "Delivery",
                         StringComparison.OrdinalIgnoreCase))
            {
                if (draft.Delivery != null)
                {
                    throw new FormatException(
                        $"Entrega duplicada del paquete {id}.");
                }

                draft.Delivery = location;
            }
            else
            {
                throw new FormatException(
                    $"packages.txt, línea {lineNumber}: " +
                    "la acción debe ser Pickup o Delivery.");
            }
        }

        return drafts
            .OrderBy(x => x.Key)
            .Select(x =>
            {
                if (x.Value.Pickup == null ||
                    x.Value.Delivery == null)
                {
                    throw new FormatException(
                        $"Al paquete {x.Key} " +
                        "le falta recogida o entrega.");
                }

                return new Package(
                    x.Key,
                    x.Value.Pickup,
                    x.Value.Delivery);
            })
            .ToList();
    }
}