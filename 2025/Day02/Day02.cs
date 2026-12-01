using System.Globalization;

namespace Day02;

internal static class Day02
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var ranges = input.Split(',');

        Console.WriteLine($"Part 1: {Part1(ranges)}");
        Console.WriteLine($"Part 2: {Part2(ranges)}");
    }

    private static double Part1(IEnumerable<string> ranges)
    {
        var invalidIdTotal = 0d;

        foreach (var range in ranges)
        {
            var startAndEnd = range.Split('-');
            var start = double.Parse(startAndEnd[0]);
            var end = double.Parse(startAndEnd[1]);

            for (var num = start; num < end + 1; num++)
            {
                var numString = num.ToString(CultureInfo.InvariantCulture);

                var halfLength = numString.Length / 2;

                if (numString[..halfLength] == numString[halfLength..])
                {
                    invalidIdTotal += num;
                }
            }
        }

        return invalidIdTotal;
    }

    private static double Part2(IEnumerable<string> ranges)
    {
        var invalidIdTotal = 0d;

        foreach (var range in ranges)
        {
            var startEnd = range.Split('-');
            var start = double.Parse(startEnd[0]);
            var end = double.Parse(startEnd[1]);

            for (var num = start; num < end + 1; num++)
            {
                var numString = num.ToString(CultureInfo.InvariantCulture);

                var sequence = "";
                foreach (var c in numString)
                {
                    if (sequence.Length == 0 || c != sequence[0])
                    {
                        sequence += c;
                        continue;
                    }

                    var nonSequenceDigits = numString.Replace(sequence, "");

                    if (nonSequenceDigits.Length == 0)
                    {
                        invalidIdTotal += num;
                        break;
                    }

                    sequence += c;
                }
            }
        }

        return invalidIdTotal;
    }
}