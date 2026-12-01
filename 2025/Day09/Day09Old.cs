using Utilities;
using File = System.IO.File;
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace Day09;

internal static class Day09Old
{
    private static readonly Dictionary<Point, bool> pointCache = new();

    private static void Main2()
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

                var area = Area(coord2, coord1);

                if (area > maxArea)
                {
                    maxArea = area;
                }
            }
        }

        return maxArea;
    }

    private static ulong Part2(Point[] coords)
    {
        var allX = coords.Select(c => c.X).ToHashSet();
        var allY = coords.Select(c => c.Y).ToHashSet();

        var redGreenTiles = GetGreenEdgePoints(coords);
        // redGreenTiles.UnionWith(GetGreenInsidePoints(coords));

        var edges = GetEdges(coords);

        var maxArea = 0UL;
        for (var i = 0; i < coords.Length; i++)
        {
            var coord1 = coords[i];

            for (var j = i + 1; j < coords.Length; j++)
            {
                var coord2 = coords[j];

                var area = Area(coord2, coord1);

                if (area <= maxArea)
                {
                    continue;
                }

                var outside = IsOutside(coords, coord1, coord2, edges, redGreenTiles);

                if (outside)
                {
                    continue;
                }

                maxArea = area;
            }
        }

        return maxArea;
    }

    private static bool IsOutside(Point[] coords, Point coord1, Point coord2, List<(Point, Point)> edges, HashSet<Point> redGreenTiles)
    {
        var corner1 = new Point(coord1.X, coord2.Y);
        var corner2 = new Point(coord2.X, coord1.Y);

        var lines = new[] { (coord1, corner1), (coord1, corner2), (coord2, corner1), (coord2, corner2) };

        foreach (var edge in edges)
        {
            foreach (var rectangleLine in lines)
            {
                if (!Intersect(edge, rectangleLine))
                {
                    continue;
                }

                var pointsAlongLine = PointsAlongLine(rectangleLine.Item1, rectangleLine.Item2);

                if (!pointsAlongLine.All(p => redGreenTiles.Contains(p) || IsPointInPolygon(coords, p)))
                {
                    return true;
                }
            }
        }

        return false;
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

    private static HashSet<Point> GetGreenEdgePoints(Point[] coords)
    {
        var points = new HashSet<Point>();

        for (var i = 0; i < coords.Length; i++)
        {
            points.UnionWith(i == coords.Length - 1
                ? PointsAlongLine(coords[i], coords[0])
                : PointsAlongLine(coords[i], coords[i + 1]));
        }

        return points;
    }

    private static HashSet<Point> PointsAlongLine(Point point1, Point point2)
    {
        var points = new HashSet<Point>();
        for (var x = Math.Min(point1.X, point2.X); x <= Math.Max(point1.X, point2.X); x++)
        {
            for (var y = Math.Min(point1.Y, point2.Y); y <= Math.Max(point1.Y, point2.Y); y++)
            {
                points.Add(new Point(x, y));
            }
        }

        return points;
    }

    public static bool Intersect((Point a, Point b) line1, (Point a, Point b) line2)
    {
        var o1 = Orientation(line1.a, line1.b, line2.a);
        var o2 = Orientation(line1.a, line1.b, line2.b);
        var o3 = Orientation(line2.a, line2.b, line1.a);
        var o4 = Orientation(line2.a, line2.b, line1.b);

        return o1 != o2 && o3 != o4;
    }

    private static int Orientation(Point p, Point coord1, Point coord2)
    {
        var val = (coord1.Y - p.Y) * (coord2.X - coord1.X) -
                  (coord1.X - p.X) * (coord2.Y - coord1.Y);

        if (val == 0) return 0;

        return (val > 0) ? 1 : 2;
    }

    private static bool IsPointInPolygon(Point[] polygon, Point point)
    {
        var result = false;

        if (pointCache.TryGetValue(point, out var isPointInPolygon))
        {
            return isPointInPolygon;
        }

        var j = polygon.Length - 1;
        for (var i = 0; i < polygon.Length; i++)
        {
            if (polygon[i].Y < point.Y && polygon[j].Y >= point.Y ||
                polygon[j].Y < point.Y && polygon[i].Y >= point.Y)
            {
                if (polygon[i].X + (point.Y - polygon[i].Y) /
                    (polygon[j].Y - polygon[i].Y) *
                    (polygon[j].X - polygon[i].X) < point.X)
                {
                    result = !result;
                }
            }
            j = i;
        }
        pointCache[point] = result;

        return result;
    }
}