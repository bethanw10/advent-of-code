using Point = Utilities.Point;

namespace Day06;

internal static class Day06
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var grid = Point.ToPointDictionary(input);       
        
        Console.WriteLine($"Part 1: {Part1(grid)}");
        Console.WriteLine($"Part 2: {Part2(grid)}");
    }

    private static int Part1(Dictionary<Point, char> grid)
    {
        var visited = Patrol(grid);

        return visited.Count;
    }

    private static HashSet<Point> Patrol(Dictionary<Point, char> grid)
    {
        var guard = grid.Single(c => c.Value == '^').Key;

        var visited = new HashSet<Point> { guard };

        var direction = Point.North;
        var ahead = guard + direction;

        while (grid.ContainsKey(ahead))
        {
            if (grid[ahead] == '.' || grid[ahead] == '^')
            {
                guard = ahead;
                visited.Add(guard);
            }
            else if (grid[ahead] == '#')
            {
                direction = TurnRight(direction);
            }

            ahead = guard + direction;
        }

        return visited;
    }

    private static int Part2(Dictionary<Point, char> grid)
    {
        var total = 0;

        var visited = Patrol(grid).Except([grid.Single(c => c.Value == '^').Key]);

        Parallel.ForEach(visited, v =>
        {
            grid[v] = '#';

            if (DoesLoop(grid))
            {
                total++;
            }

            grid[v] = '.';
        });

        return total;
    }

    private static bool DoesLoop(Dictionary<Point, char> grid)
    {
        var guard = grid.Single(c => c.Value == '^').Key;

        var direction = Point.North;

        var visited = new HashSet<(Point, Point)> { (guard, direction) };

        var ahead = guard + direction;

        while (grid.ContainsKey(ahead))
        {
            if (grid[ahead] == '.' || grid[ahead] == '^')
            {
                guard = ahead;

                if (!visited.Add((guard, direction)))
                {
                    return true;
                }
            }
            else if (grid[ahead] == '#')
            {
                direction = TurnRight(direction);
            }

            ahead = guard + direction;
        }

        return false;
    }

    private static Point TurnRight(Point pos)
    {
        if (pos == Point.North) { return Point.East; }

        if (pos == Point.East) { return Point.South; }

        if (pos == Point.South) { return Point.West; }

        if (pos == Point.West) { return Point.North; }

        throw new Exception("Unexpected direction");
    }
}