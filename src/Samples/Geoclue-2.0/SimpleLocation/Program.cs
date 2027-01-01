if (!OperatingSystem.IsLinux())
    return;

Geoclue.Module.Initialize();

var simple = Geoclue.Simple.NewSync("", Geoclue.AccuracyLevel.Exact, null);
var location = simple.GetLocation();

Console.WriteLine($"Latitude: {location.Latitude}, Longitude: {location.Longitude}");
