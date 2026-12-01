using System;
using System.Collections.Generic;
using System.Linq;

namespace Utilities;

public record Point(int X, int Y)
{
    public readonly int X = X;
    public readonly int Y = Y;

    public static readonly Point North = new(0, -1);
    public static readonly Point East = new(1, 0);
    public static readonly Point South = new(0, 1);
    public static readonly Point West = new(-1, 0);

    public static readonly Point NorthEast = new(1, -1);
    public static readonly Point SouthEast = new(1, 1);
    public static readonly Point NorthWest = new(-1, -1);
    public static readonly Point SouthWest = new(-1, 1);

    public static readonly Point[] Directions =
    [
        North, NorthEast, East, SouthEast, South, SouthWest, West, NorthWest
    ];

    public static readonly Point[] CardinalDirections = [ North, East, South, West ];

    public static Dictionary<Point, char> ToPointDictionary(string input)
    {
        var grid = input.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);

        var map = new Dictionary<Point, char>();
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[y].Length; x++)
            {
                map[new Point(x, y)] = grid[y][x];
            }
        }

        return map;
    }

    public IEnumerable<T> Neighbours<T>(IReadOnlyDictionary<Point, T> grid) =>
        Directions
            .Select(d => new Point(d.X + X, d.Y + Y))
            .Where(grid.ContainsKey)
            .Select(p => grid[p]);

    public override string ToString() => $"{X}, {Y}";

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
}