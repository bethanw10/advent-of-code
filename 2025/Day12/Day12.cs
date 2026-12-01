using File = System.IO.File;

namespace Day12;

internal static class Day12
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var regions = input
            .Split($"{Environment.NewLine}{Environment.NewLine}")[^1]
            .Split(Environment.NewLine);

        Console.WriteLine($"Part 1: {Part1(regions)}");
    }

    private static int Part1(string[] regions) =>
        regions
            .Select(region =>
            {
                var split = region.Split(": ");
                var size = split[0].Split("x").Select(int.Parse).ToArray();
                var totalPresents = split[1].Split(" ").Select(int.Parse).Sum();

                return (Area: size[0] * size[1], TotalPresents: totalPresents);
            })
            .Count(s => s.Area >= s.TotalPresents * 9);
}