using Utilities;

namespace Day07;

internal static class Day07
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        Console.WriteLine($"Part 1: {Part1(Point.ToPointDictionary(input))}");
        Console.WriteLine($"Part 2: {Part2(Point.ToPointDictionary(input))}");
    }

    private static int Part1(Dictionary<Point, char> diagram)
    {
        var splits = 0;

        foreach (var (coord, c) in diagram)
        {
            if (c is '.' or '^')
            {
                continue;
            }

            var below = new Point(coord.X, coord.Y + 1);

            if (!diagram.TryGetValue(below, out var charBelow))
            {
                continue;
            }

            switch (charBelow)
            {
                case '.':
                    diagram[below] = '|';
                    break;
                case '^':
                    splits += 1;
                    diagram[new Point(below.X + 1, below.Y)] = '|';
                    diagram[new Point(below.X - 1, below.Y)] = '|';
                    break;
            }
        }

        return splits;
    }

    private static ulong Part2(Dictionary<Point, char> diagram)
    {
        var paths = new Dictionary<Point, ulong>();

        foreach (var (coord, value) in diagram)
        {
            if (value is '.' or '^')
            {
                continue;
            }

            var below = new Point(coord.X, coord.Y + 1);

            if (!diagram.TryGetValue(below, out var valueBelow))
            {
                continue;
            }

            var numPaths = paths.GetValueOrDefault(coord, 1UL);
            
            var newPaths = new List<Point>();
            if (valueBelow is '.' or '|')
            {
                newPaths.Add(below);
            }
            else if (valueBelow == '^')
            {
                newPaths.Add(new Point(below.X - 1, below.Y));
                newPaths.Add(new Point(below.X + 1, below.Y));
            }

            foreach (var point in newPaths)
            {
                diagram[point] = '|';
                paths[point] = numPaths + paths.GetValueOrDefault(point, 0UL);
            }

            //Print(paths, diagram);
        }

        var maxY = paths.Select(d => d.Key.Y).Max();
        return paths
            .Where(d => d.Key.Y == maxY && d.Value != '.')
            .Aggregate(0UL, (a, c) => a + ulong.Parse(c.Value.ToString()));
    }

    private static void Print<T>(Dictionary<Point, T> diagram, Dictionary<Point, char> points)
    {
        var maxX = diagram.Any() ? diagram.MaxBy(d => d.Key.X).Key.X : 0;
        var maxY = diagram.Any() ?  diagram.MaxBy(d => d.Key.Y).Key.Y : 0;

        for (var y = 0; y <= maxY; y++)
        {
            for (var x = 0; x <= maxX; x++)
            {
                if (diagram.TryGetValue(new Point(x, y), out var value))
                {
                    Console.Write(value);
                }
                else
                {
                    Console.Write(points[new Point(x, y)]);
                }
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine();
    }
}