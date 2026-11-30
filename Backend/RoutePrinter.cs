namespace Backend;

public static class RoutePrinter
{
    public static void Print(
        Graph<string> city,
        IReadOnlyList<Package> packages,
        string start,
        RoutePlanner planner,
        List<Stop> route)
    {
        Console.WriteLine(
            $"Posición inicial: {start}");

        Console.WriteLine(
            $"Paquetes: {packages.Count}   " +
            $"Ubicaciones: {city.Vertices.Count}   " +
            $"Calles: {city.StreetCount} " +
            $"({city.OneWayStreetCount} " +
            "de un solo sentido)");

        string current = start;
        int number = 1;
        long total = 0;

        foreach (var stop in route)
        {
            int meters =
                planner.DistanceBetween(
                    current,
                    stop.Location);

            total += meters;

            string action =
                stop.Kind == StopKind.Pickup
                    ? "recoger"
                    : "entregar";

            Console.WriteLine(
                $"{number}. Ir de {current} " +
                $"a {stop.Location} " +
                $"({meters} m): " +
                $"{action} paquete " +
                $"{stop.PackageId}.");

            if (current != stop.Location)
            {
                Console.WriteLine(
                    "   Camino: " +
                    string.Join(
                        " -> ",
                        planner.PathBetween(
                            current,
                            stop.Location)));
            }

            current = stop.Location;
            number++;
        }

        Console.WriteLine();

        Console.WriteLine(
            "Todos los paquetes fueron " +
            "recogidos y entregados.");

        Console.WriteLine(
            $"Recorrido total: " +
            $"{total / 1000.0:F2} km");
    }
}