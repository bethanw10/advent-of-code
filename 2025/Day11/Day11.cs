using File = System.IO.File;

namespace Day11;

internal static class Day11
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var devices = new Dictionary<string, string[]>();
        foreach (var deviceOutput in input.Split("\n").Select(device => device.Split(":")))
        {
            devices[deviceOutput[0]] = deviceOutput[1].Trim().Split(" ");
        }

        Console.WriteLine($"Part 1: {Part1(devices)}");
        Console.WriteLine($"Part 2: {Part2(devices)}");
    }

    private static int Part1(Dictionary<string, string[]> devices)
    {
        var queue = new Queue<List<string>>();
        queue.Enqueue(["you"]);
        var paths = 0;

        while (queue.Count > 0)
        {
            var currentPath = queue.Dequeue();
            var currentDevice = currentPath.Last();

            if (currentDevice == "out")
            {
                paths++;
                continue;
            }

            var unvisitedDevices = devices[currentDevice].Where(o => !currentPath.Contains(o));
            foreach (var device in unvisitedDevices)
            {
                var newPath = new List<string>(currentPath) { device };

                queue.Enqueue(newPath);
            }
        }

        return paths;
    }

    private static long Part2(Dictionary<string, string[]> devices)
    {
        var svrToFft = NumPaths(devices, "svr", "fft");
        var fftToDac = NumPaths(devices, "fft", "dac");
        var dacToOut = NumPaths(devices, "dac", "out");

        return svrToFft * fftToDac * dacToOut;
    }

    private static long NumPaths(Dictionary<string, string[]> devices, string from, string to)
    {
        var connected = FindConnectedDevices(devices, to);
        var queue = new Queue<List<string>>();
        queue.Enqueue([from]);
        var paths = new List<List<string>>();

        while (queue.Count > 0)
        {
            var path = queue.Dequeue();
            var currentDevice = path.Last();

            if (currentDevice == to)
            {
                paths.Add(path);

                continue;
            }

            if (currentDevice == "out" || !connected.Contains(currentDevice))
            {
                continue;
            }

            var possibleDevices = devices[currentDevice].Where(o => !path.Contains(o));

            foreach (var device in possibleDevices)
            {
                var newPath = new List<string>(path) { device };

                queue.Enqueue(newPath);
            }
        }

        return paths.Count;
    }

    private static HashSet<string> FindConnectedDevices(Dictionary<string, string[]> devices, string device)
    {
        var allConnected = new HashSet<string>([device]);

        var currentDevices = new List<string> { device };

        while (currentDevices.Count != 0)
        {
            var nextDevices = new List<string>();
            foreach (var c in currentDevices)
            {
                var connected = devices
                    .Where(d => !allConnected.Contains(d.Key) && d.Value.Contains(c))
                    .Select(d => d.Key)
                    .ToList();

                allConnected.UnionWith(connected);

                nextDevices.AddRange(connected);
            }

            currentDevices = nextDevices;
        }

        return allConnected;
    }
}