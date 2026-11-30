namespace Backend;

public sealed class RoutePlanner
{
    private readonly IReadOnlyList<Package> packages;
    private readonly string start;
    private readonly ShortestPaths paths;

    public RoutePlanner(
        Graph<string> city,
        IReadOnlyList<Package> packages,
        string start)
    {
        this.packages = packages;
        this.start = start;

        var important = packages
            .SelectMany(p => new[]
            {
                p.Pickup,
                p.Delivery
            })
            .Append(start)
            .Distinct()
            .ToList();

        paths =
            new ShortestPaths(city, important);

        foreach (var from in important)
        {
            foreach (var to in important)
            {
                if (paths.Distance(from, to)
                    == int.MaxValue)
                {
                    throw new InvalidOperationException(
                        $"No existe ruta de {from} a {to} " +
                        "respetando los sentidos.");
                }
            }
        }
    }

    public List<Stop> Plan()
    {
        if (packages.Count <= 8)
        {
            return ExactSmall();
        }

        List<Stop>? best = null;
        long bestCost = long.MaxValue;

        for (int seed = 1; seed <= 80; seed++)
        {
            var order = packages
                .OrderBy(package =>
                    new Random(
                        seed * 7919 + package.Id)
                    .Next())
                .ToList();

            var route =
                new List<Stop>();

            foreach (var package in order)
            {
                InsertBest(route, package);
            }

            RelocatePackages(route);

            var cost =
                TotalDistance(route);

            if (cost < bestCost)
            {
                bestCost = cost;
                best = new List<Stop>(route);
            }
        }

        return best!;
    }

    private void InsertBest(
        List<Stop> route,
        Package package)
    {
        var pickup = new Stop(
            package.Pickup,
            StopKind.Pickup,
            package.Id);

        var delivery = new Stop(
            package.Delivery,
            StopKind.Delivery,
            package.Id);

        List<Stop>? best = null;
        long bestCost = long.MaxValue;

        for (int i = 0;
             i <= route.Count;
             i++)
        {
            for (int j = i + 1;
                 j <= route.Count + 1;
                 j++)
            {
                var candidate =
                    new List<Stop>(route);

                candidate.Insert(i, pickup);
                candidate.Insert(j, delivery);

                var cost =
                    TotalDistance(candidate);

                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = candidate;
                }
            }
        }

        route.Clear();
        route.AddRange(best!);
    }

    private void RelocatePackages(
        List<Stop> route)
    {
        bool improved;

        do
        {
            improved = false;

            foreach (var package in packages)
            {
                long oldCost =
                    TotalDistance(route);

                var candidate = route
                    .Where(stop =>
                        stop.PackageId != package.Id)
                    .ToList();

                InsertBest(
                    candidate,
                    package);

                if (TotalDistance(candidate)
                    < oldCost)
                {
                    route.Clear();
                    route.AddRange(candidate);

                    improved = true;
                }
            }
        }
        while (improved);
    }

    private List<Stop> ExactSmall()
    {
        var best =
            new List<Stop>();

        long bestCost =
            long.MaxValue;

        var route =
            new List<Stop>();

        var picked =
            new HashSet<int>();

        var delivered =
            new HashSet<int>();

        void Search(
            string current,
            long cost)
        {
            if (cost >= bestCost)
            {
                return;
            }

            if (delivered.Count ==
                packages.Count)
            {
                bestCost = cost;

                best =
                    new List<Stop>(route);

                return;
            }

            foreach (var package in packages)
            {
                Stop? next = null;

                if (!picked.Contains(package.Id))
                {
                    next = new Stop(
                        package.Pickup,
                        StopKind.Pickup,
                        package.Id);
                }
                else if (!delivered.Contains(
                             package.Id))
                {
                    next = new Stop(
                        package.Delivery,
                        StopKind.Delivery,
                        package.Id);
                }

                if (next is null)
                {
                    continue;
                }

                var stop = next.Value;

                int distance =
                    paths.Distance(
                        current,
                        stop.Location);

                route.Add(stop);

                if (stop.Kind ==
                    StopKind.Pickup)
                {
                    picked.Add(package.Id);
                }
                else
                {
                    delivered.Add(package.Id);
                }

                Search(
                    stop.Location,
                    cost + distance);

                if (stop.Kind ==
                    StopKind.Pickup)
                {
                    picked.Remove(package.Id);
                }
                else
                {
                    delivered.Remove(package.Id);
                }

                route.RemoveAt(
                    route.Count - 1);
            }
        }

        Search(start, 0);

        return best;
    }

    public long TotalDistance(
        IReadOnlyList<Stop> route)
    {
        long total = 0;
        string current = start;

        foreach (var stop in route)
        {
            total += paths.Distance(
                current,
                stop.Location);

            current = stop.Location;
        }

        return total;
    }

    public bool IsValid(
        IReadOnlyList<Stop> route)
    {
        var picked =
            new HashSet<int>();

        var delivered =
            new HashSet<int>();

        foreach (var stop in route)
        {
            if (stop.Kind ==
                StopKind.Pickup)
            {
                if (!picked.Add(
                        stop.PackageId))
                {
                    return false;
                }
            }
            else
            {
                if (!picked.Contains(
                        stop.PackageId) ||
                    !delivered.Add(
                        stop.PackageId))
                {
                    return false;
                }
            }
        }

        return packages.All(p =>
            picked.Contains(p.Id) &&
            delivered.Contains(p.Id));
    }

    public List<string> PathBetween(
        string from,
        string to)
    {
        return paths.Path(from, to);
    }

    public int DistanceBetween(
        string from,
        string to)
    {
        return paths.Distance(from, to);
    }
}