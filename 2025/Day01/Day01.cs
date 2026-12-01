
namespace Day01;

internal static class Day01
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var lines = input.Trim().Split();

        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
    }

    private static int Part1(IEnumerable<string> lines)
    {
        var dial = 50;
        var numTimesDialAt0 = 0;

        foreach (var line in lines)
        {
            var direction = line[0];
            var rotations = int.Parse(line[1..]);

            if (direction == 'R')
            {
                dial += rotations;
            }
            else
            {
                dial -= rotations;
            }

            if (dial < 0)
            {
                var modulo = dial % -100;
                dial = modulo == 0 ? 0 : 100 + modulo;
            }
            else if (dial > 99) 
            {
                dial %= 100;
            }

            if (dial == 0)
            {
                numTimesDialAt0++;
            }
        }

        return numTimesDialAt0;
    }

    private static int Part2(IEnumerable<string> lines)
    {
        var dial = 50;
        var numTimesDialAt0 = 0;

        foreach (var line in lines)
        {
            var direction = line[0];
            var rotations = int.Parse(line[1..]);

            var delta = direction == 'R' ? 1 : -1;

            for (var i = 0; i < rotations; i++)
            {
                dial += delta;

                if (dial % 100 == 0)
                {
                    numTimesDialAt0++;
                }
            }
        }

        return numTimesDialAt0;
    }
}