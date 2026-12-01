namespace Day03;

internal static class Day03
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var banks = input.Split();

        Console.WriteLine($"Part 1: {Part1(banks)}");
        Console.WriteLine($"Part 2: {Part2(banks)}");
    }

    private static double Part1(IEnumerable<string> banks)
    {
        var totalJoltage = 0d;

        foreach (var bank in banks)
        {
            var maxBattery = bank[..^1].Max();
            var index = bank.IndexOf(maxBattery);

            var remainingBatteries = bank[(index + 1)..];
            var secondMaxBattery = remainingBatteries.Max();

            totalJoltage += int.Parse($"{maxBattery}{secondMaxBattery}");
        }

        return totalJoltage;
    }

    private static double Part2(IEnumerable<string> banks)
    {
        var totalJoltage = 0d;

        foreach (var bank in banks)
        {
            var maxBatteries = new List<char>();
            var remainingBatteries = bank;

            for (var i = 12; i >= 1; i--)
            {
                var maxBattery = remainingBatteries[..^(i-1)].Max();
                var index = remainingBatteries.IndexOf(maxBattery);

                maxBatteries.Add(maxBattery);

                remainingBatteries = remainingBatteries[(index + 1)..];
            }

            totalJoltage += double.Parse(new string(maxBatteries.ToArray()));
        }

        return totalJoltage;
    }
}