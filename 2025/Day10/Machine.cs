namespace Day10;

#pragma warning disable CS8602
public class Machine
{
    public int OnState { get; }

    public IEnumerable<int> ButtonsAsInt { get; }

    public int[][] Buttons { get; }

    public int[] Joltages { get; }

    public Machine(string instructions)
    {
        var input = instructions.Split(' ');

        OnState = input[0][1..^1]
            .Select((c, i) => c == '#' ? 1 << i : 0)
            .Sum();

        Buttons = input[1..^1]
            .Select(i => i[1..^1]
                .Split(",")
                .Select(int.Parse)
                .ToArray())
            .ToArray();

        ButtonsAsInt = Buttons.Select(i => i.Sum(n => 1 << n));

        Joltages = input[^1].Trim()[1..^1]
            .Split(",")
            .Select(int.Parse)
            .ToArray();
    }
}