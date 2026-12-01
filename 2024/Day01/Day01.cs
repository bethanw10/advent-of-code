namespace Day01;

internal static class Day01
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var lists = input
            .Split("\n")
            .Select(i => i.Split(" ", StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray())
            .ToArray();

        var list1 = lists.Select(i => i[0]).Order().ToArray();
        var list2 = lists.Select(i => i[1]).Order().ToArray();

        Console.WriteLine($"Part 1: {Part1(list1, list2)}");
        Console.WriteLine($"Part 2: {Part2(list1, list2)}");
    }

    private static int Part1(int[] list1, int[] list2) => 
        list1.Select((num, i) => Math.Abs(num - list2[i])).Sum();

    private static int Part2(int[] list1, int[] list2) => 
        list1.Sum(l1 => list2.Count(l2 => l2 == l1) * l1);
}