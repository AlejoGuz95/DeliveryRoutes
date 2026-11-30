using Backend;

try
{
    string cityPath;
    string packagePath;
    string start;

    if (args.Length >= 3)
    {
        cityPath = args[0];
        packagePath = args[1];
        start = args[2].Trim();
    }
    else
    {
        Console.Write("Ruta de city.txt: ");
        cityPath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Ruta de packages.txt: ");
        packagePath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Posición inicial: ");
        start = Console.ReadLine()?.Trim() ?? "";
    }

    var city = CityFile.Load(cityPath);

    if (!city.Contains(start))
    {
        throw new ArgumentException(
            $"La posición inicial {start} no existe en el mapa.");
    }

    var packages = PackageFile.Load(
        packagePath,
        city);

    var planner = new RoutePlanner(
        city,
        packages,
        start);

    var route = planner.Plan();

    if (!planner.IsValid(route))
    {
        throw new InvalidOperationException(
            "La ruta calculada no es válida.");
    }

    RoutePrinter.Print(
        city,
        packages,
        start,
        planner,
        route);
}
catch (Exception ex)
{
    Console.Error.WriteLine(
        $"Error: {ex.Message}");

    Environment.ExitCode = 1;
}