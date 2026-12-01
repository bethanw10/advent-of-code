using Microsoft.Z3;
using File = System.IO.File;
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace Day10;

internal static class Day10
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var machines = input.Split("\n").Select(i => new Machine(i)).ToArray();

        Console.WriteLine($"Part 1: {Part1(machines)}");
        Console.WriteLine($"Part 2: {Part2(machines)}");
    }

    private static int Part1(IEnumerable<Machine> machines)
    {
        var buttonPresses = 0;

        foreach (var machine in machines)
        {
            var states = new Stack<int>();
            var lowestPresses = int.MaxValue;
            states.Push(0);

            lowestPresses = SolvePart1(machine, states, lowestPresses);

            buttonPresses += lowestPresses;
        }

        return buttonPresses;
    }

    private static long Part2(IEnumerable<Machine> machines)
    {
        return machines.Sum(SolvePart2);
    }

    // Should have done BFS
    private static int SolvePart1(Machine machine, Stack<int> states, int lowestPresses)
    {
        foreach (var button in machine.ButtonsAsInt)
        {
            var newState = states.Peek() ^ button;

            if (newState == machine.OnState)
            {
                return states.Count;
            }

            if (states.Contains(newState) || states.Count >= lowestPresses)
            {
                continue;
            }

            states.Push(newState);
            lowestPresses = SolvePart1(machine, states, lowestPresses);
            states.Pop();
        }

        return lowestPresses;
    }

    // From https://github.com/spj2401Dev/AOC-25/blob/master/Day10/Program.cs
    private static long SolvePart2(Machine machine)
    {
        using var ctx = new Context();
        using var opt = ctx.MkOptimize();

        var presses = Enumerable.Range(0, machine.Buttons.Length)
            .Select(i => ctx.MkIntConst($"p{i}"))
            .ToArray();

        foreach (var press in presses)
        {
            opt.Add(ctx.MkGe(press, ctx.MkInt(0)));
        }

        for (var i = 0; i < machine.Joltages.Length; i++)
        {
            var affecting = presses.Where((_, j) => machine.Buttons[j].Contains(i)).ToArray();
            if (affecting.Length > 0)
            {
                var sum = affecting.Length == 1 ? affecting[0] : ctx.MkAdd(affecting);
                opt.Add(ctx.MkEq(sum, ctx.MkInt(machine.Joltages[i])));
            }
        }

        opt.MkMinimize(presses.Length == 1 ? presses[0] : ctx.MkAdd(presses));
        opt.Check();

        var model = opt.Model;
        return presses.Sum(p => ((IntNum)model.Evaluate(p, true)).Int64);
    }
}

public static class Extensions
{
    public static string Binary(this int inputByte)
    {
        return $"{new string(Convert.ToString(inputByte, toBase: 2).PadLeft(8, '0').Reverse().ToArray())}";
    }
}