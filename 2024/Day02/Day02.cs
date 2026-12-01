namespace Day02;

internal static class Day02
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var reports = input
            .Split('\n')
            .Select(i => i.Split(" ").Select(int.Parse).ToArray())
            .ToArray();

        Console.WriteLine($"Part 1: {Part1(reports)}");
        Console.WriteLine($"Part 2: {Part2(reports)}");
    }

    private static int Part1(int[][] reports) => reports.Count(IsSafe);

    private static int Part2(int[][] reports) => 
        reports.Count(report => IsSafe(report) || 
        report.Select((_, i) => report.Without(i)).Any(IsSafe));

    private static int[] Without(this int[] report, int index) => report.Where((_, i) => index != i).ToArray();

    private static bool IsSafe(int[] report)
    {
        var increasing = report[0] < report[1];

        for (var i = 0; i < report.Length - 1; i++)
        {
            var diff = report[i] - report[i + 1];

            if (Math.Abs(diff) is < 1 or > 3)
            {
                return false;
            }

            if (increasing != diff < 0)
            {
                return false;
            }
        }

        return true;
    }
}