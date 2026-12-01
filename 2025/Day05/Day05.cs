#pragma warning disable CS8602 // Dereference of a possibly null reference.
using Range = Utilities.Range;

namespace Day05;

internal static class Day05
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var lists = input.Split("\r\n\r\n");

        var ranges = lists[0].Split("\n")
            .Select(range => range.Split("-"))
            .Select(numbers => new Range(double.Parse(numbers[0]), double.Parse(numbers[1])))
            .ToArray();

        var ingredients = lists[1].Split("\n").Select(double.Parse).ToArray();

        Console.WriteLine($"Part 1: {Part1(ranges, ingredients)}");
        Console.WriteLine($"Part 2: {Part2(ranges)}");
    }

    private static int Part1(Range[] ranges, IEnumerable<double> ingredients) => 
        ingredients.Count(ingredient => ranges.Any(range => range.Contains(ingredient)));

    private static double Part2(Range[] ranges)
    {
        var merged = new List<Range>();

        ranges = ranges.OrderBy(r => r.Start).ToArray();

        var currentRange = ranges[0];

        foreach (var (start, end) in ranges)
        {
            if (currentRange.Contains(start))
            {
                if (end > currentRange.End)
                {
                    currentRange = currentRange with { End = end };
                }
            }
            else
            {
                merged.Add(currentRange);
                currentRange = new Range(start, end);
            }
        }

        return currentRange.Length + merged.Sum(r => r.Length);
    }
}