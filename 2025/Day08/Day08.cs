using System.Numerics;
using File = System.IO.File;

namespace Day08;

internal static class Day08
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var coords = input.Split("\r\n").Select(i => i.Split(",").Select(float.Parse).ToArray());

        var vectors = coords.Select(coord => new Vector3(coord[0], coord[1], coord[2])).ToList();

        Console.WriteLine($"Part 1: {Part1(vectors)}");
        Console.WriteLine($"Part 2: {Part2(vectors)}");
    }

    private static int Part1(IReadOnlyList<Vector3> coords)
    {
        var distances = CalculateDistances(coords);

        var circuits = coords.Select(c => new HashSet<Vector3> { c }).ToList();

        for (var i = 0; i < 1000; i++)
        {
            var (coord1, coord2, _) = distances[i];

            var coord1Circuit = circuits.Single(c => c.Contains(coord1));
            var coord2Circuit = circuits.Single(c => c.Contains(coord2));

            if (coord1Circuit == coord2Circuit)
            {
                continue;
            }

            circuits.Remove(coord2Circuit);
            coord1Circuit.UnionWith(coord2Circuit);
        }

        return circuits.OrderByDescending(c => c.Count)
            .Select(c => c.Count)
            .Take(3).Aggregate((c, a) => c * a);
    }

    private static long Part2(IReadOnlyList<Vector3> coords)
    {
        var distances = CalculateDistances(coords);

        var circuits = coords.Select(c => new HashSet<Vector3> { c }).ToList();

        var coord1 = Vector3.Zero;
        var coord2 = Vector3.Zero;
        while (circuits.Count > 1)
        {
            (coord1, coord2, var distance) = distances.First();
            distances.Remove((coord1, coord2, distance));

            var coord1Circuit = circuits.Single(c => c.Any(coord => coord == coord1));
            var coord2Circuit = circuits.Single(c => c.Any(coord => coord == coord2));

            if (coord1Circuit == coord2Circuit)
            {
                continue;
            }

            circuits.Remove(coord2Circuit);
            coord1Circuit.UnionWith(coord2Circuit);
        }

        return (long)coord1.X * (long)coord2.X;
    }

    private static List<(Vector3 coord1, Vector3 coord2, float distance)> CalculateDistances(IReadOnlyList<Vector3> coords)
    {
        var distances = new Stack<(Vector3 coord1, Vector3 coord2, float distance)>();

        for (var i = 0; i < coords.Count; i++)
        {
            var coord1 = coords[i];

            for (var j = i + 1; j < coords.Count; j++)
            {
                var coord2 = coords[j];
                distances.Push((coord1, coord2, Vector3.DistanceSquared(coord1, coord2)));
            }
        }

        return distances.OrderBy(d => d.distance).ToList();
    }

    private static void Print(List<HashSet<Vector3>> circuits)
    {
        foreach (var hashSet in circuits)
        {
            Console.WriteLine(string.Join(", ", hashSet));
        }

        Console.WriteLine();
    }
}