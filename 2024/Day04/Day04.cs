using Utilities;

namespace Day04;

internal static class Day04
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var wordSearch = Point.ToPointDictionary(input);

        Console.WriteLine($"Part 1: {Part1(wordSearch)}");
        Console.WriteLine($"Part 2: {Part2(wordSearch)}");
    }

    private static int Part1(IReadOnlyDictionary<Point, char> grid) => 
        grid.Where(p => p.Value == 'X').Sum(p => TotalXmasFrom(grid, p.Key.X, p.Key.Y));

    private static int Part2(IReadOnlyDictionary<Point, char> grid)
    {
        return grid.Where(p => p.Value == 'A').Count(p => CrossMasAt(grid, p.Key.X, p.Key.Y));
    }

    private static int TotalXmasFrom(IReadOnlyDictionary<Point, char> grid, int x, int y)
    {
        var total = 0;

        foreach (var (dx, dy) in Point.Directions)
        {
            var m = grid.GetValueOrDefault(new Point(x + dx, y + dy));
            var a = grid.GetValueOrDefault(new Point(x + dx * 2, y + dy * 2));
            var s = grid.GetValueOrDefault(new Point(x + dx * 3, y + dy * 3));

            if (m == 'M' && a == 'A' && s == 'S')
            {
                total++;
            }
        }

        return total;
    }

    private static bool CrossMasAt(IReadOnlyDictionary<Point, char> grid, int x, int y)
    {
        var upRight = grid.GetValueOrDefault(new Point(x + 1, y + 1));
        var upLeft = grid.GetValueOrDefault(new Point(x - 1, y + 1));
        var downRight = grid.GetValueOrDefault(new Point(x + 1, y - 1));
        var downLeft = grid.GetValueOrDefault(new Point(x - 1, y - 1));

        return upRight is 'M' or 'S' && upLeft is 'M' or 'S' &&
               downRight is 'M' or 'S' && downLeft is 'M' or 'S' &&
               upLeft != downRight && upRight != downLeft;
    }

}