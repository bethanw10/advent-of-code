namespace Day05;

internal static class Day05
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var split = input.Split("\r\n\r\n");

        var rules = split[0].Split("\n")
            .Select(range => range.Split("|"))
            .Select(numbers => (int.Parse(numbers[0]), int.Parse(numbers[1])))
            .ToList();

        var manuals = split[1].Split("\n")
            .Select(i => i.Split(",").Select(int.Parse).ToList())
            .ToArray();

        Console.WriteLine($"Part 1: {Part1(rules, manuals)}");
        Console.WriteLine($"Part 2: {Part2(rules, manuals)}");
    }

    private static int Part1(List<(int, int)> rules, List<int>[] manuals) =>
        manuals.Where(m => IsCorrectlyOrdered(rules, m))
            .Select(m => m[m.Count / 2])
            .Sum();

    private static bool IsCorrectlyOrdered(List<(int, int)> rules, List<int> manual)
    {
        foreach (var (before, after) in rules)
        {
            var beforeIndex = manual.IndexOf(before);
            var afterIndex = manual.IndexOf(after);

            if (beforeIndex != -1 && afterIndex != -1 && 
                beforeIndex > afterIndex)
            {
                return false;
            }
        }

        return true;
    }

    private static int Part2(List<(int before, int after)> rules, List<int>[] manuals)
    {
        var pageCompare = Comparer<int>.Create((x, y) => Comparison(x, y, rules));

        return manuals.Where(m => !IsCorrectlyOrdered(rules, m))
            .Select(m => m.OrderBy(x => x, pageCompare).ToArray())
            .Select(m => m[m.Length / 2])
            .Sum();
    }

    private static int Comparison(int x, int y, List<(int, int)> rules) => rules.Contains((x, y)) ? -1 : 1;
}