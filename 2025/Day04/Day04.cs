using Utilities;

namespace Day04;

internal static class Day04
{
    private const char ROLL = '@';

    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var map = Point.ToPointDictionary(input);

        Console.WriteLine($"Part 1: {Part1(map)}");
        Console.WriteLine($"Part 2: {Part2(map)}");
    }

    private static int Part1(IReadOnlyDictionary<Point, char> grid) => AccessibleRolls(grid).Count();

    private static int Part2(Dictionary<Point, char> grid)
    {
        List<Point> accessible;
        var totalRemoved = 0;
    
        do
        {
            accessible = AccessibleRolls(grid).ToList();
            accessible.ForEach(p => grid[p] = '.');
            totalRemoved += accessible.Count;
        } while (accessible.Count != 0);
    
        return totalRemoved;
    }
    
    private static IEnumerable<Point> AccessibleRolls(IReadOnlyDictionary<Point, char> grid) =>
        grid.Where(x => x.Value == ROLL &&
                        x.Key.Neighbours(grid).Count(p => p == ROLL) < 4)
            .Select(x => x.Key);
}