using Utilities;
using File = System.IO.File;
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace Day09;

internal static class Day09
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var coords = input.Split("\n")
            .Select(i => i.Split(","))
            .Select(i => new Point(int.Parse(i[0]), int.Parse(i[1])))
            .ToArray();

        Console.WriteLine($"Part 1: {Part1(coords)}");
        Console.WriteLine($"Part 2: {Part2(coords)}");
    }

    private static ulong Part1(Point[] coords)
    {
        var maxArea = 0UL;
        for (var i = 0; i < coords.Length; i++)
        {
            var coord1 = coords[i];

            for (var j = i + 1; j < coords.Length; j++)
            {
                var coord2 = coords[j];

                var area = Area(coord1, coord2);

                if (area > maxArea)
                {
                    maxArea = area;
                }
            }
        }

        return maxArea;
    }

    // Does not account for 'C shapes', but the input has none
    // #-----#
    // |.....|
    // #--#..|
    //    |..|
    // #--#..|
    // |.....|
    // #-----#
    private static ulong Part2(Point[] coords)
    {
        var edges = GetEdges(coords);

        var maxArea = 0UL;
        for (var i = 0; i < coords.Length; i++)
        {
            var coord1 = coords[i];

            for (var j = i + 1; j < coords.Length; j++)
            {
                var coord2 = coords[j];

                var area = Area(coord2, coord1);

                if (area <= maxArea || edges.Any(edge => Intersect(edge, (coord1, coord2))))
                {
                    continue;
                }


                maxArea = area;
            }
        }

        return maxArea;
    }

    private static List<(Point, Point)> GetEdges(Point[] coords)
    {
        return coords.Select((t, i) => i == coords.Length - 1
                ? (t, coords[0])
                : (t, coords[i + 1]))
            .ToList();
    }

    private static ulong Area(Point coord2, Point coord1) =>
        (ulong)(Math.Abs(coord2.X - coord1.X) + 1) *
        (ulong)(Math.Abs(coord2.Y - coord1.Y) + 1);

    private static bool Intersect((Point p1, Point p2) edge, (Point p1, Point p2) rectangle)
    {
        var rMin = new Point(Math.Min(rectangle.p1.X, rectangle.p2.X), Math.Min(rectangle.p1.Y, rectangle.p2.Y));
        var rMax = new Point(Math.Max(rectangle.p1.X, rectangle.p2.X), Math.Max(rectangle.p1.Y, rectangle.p2.Y));

        return edge.p1.X == edge.p2.X
            ? edge.p1.X > rMin.X && edge.p1.X < rMax.X &&
              !(rMin.Y >= Math.Max(edge.p1.Y, edge.p2.Y) || rMax.Y <= Math.Min(edge.p1.Y, edge.p2.Y))
            : edge.p1.Y > rMin.Y && edge.p1.Y < rMax.Y &&
              !(rMin.X >= Math.Max(edge.p1.X, edge.p2.X) || rMax.X <= Math.Min(edge.p1.X, edge.p2.X));
    }
}