using System.Text.RegularExpressions;

namespace Day03;

internal static class Day03
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        Console.WriteLine($"Part 1: {Part1(input)}");
        Console.WriteLine($"Part 2: {Part2(input)}");
    }

    private static int Part1(string input) => 
        ProgramRegex.Mul().Matches(input).Sum(Calculate);

    private static int Part2(string input)
    {
        var enabled = true;
        var total = 0;

        foreach (Match match in ProgramRegex.Instructions().Matches(input))
        {
            switch (match.Groups["instruction"].Value)
            {
                case "mul":
                    if (!enabled)
                    {
                        continue;
                    }

                    total += Calculate(match);
                    break;

                case "do":
                    enabled = true;
                    break;

                case "don't":
                    enabled = false;
                    break;
            }
        }

        return total;
    }

    private static int Calculate(Match mulMatch) =>
        int.Parse(mulMatch.Groups["x"].Value) * int.Parse(mulMatch.Groups["y"].Value);
}

public static partial class ProgramRegex
{
    [GeneratedRegex(@"mul\((?<x>\d+),(?<y>\d+)\)")]
    public static partial Regex Mul();

    [GeneratedRegex(@"(?<instruction>mul|do|don't)\((?<x>\d*),?(?<y>\d*)\)")]
    public static partial Regex Instructions();
}