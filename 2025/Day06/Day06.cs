namespace Day06;

internal static class Day06
{
    private static void Main()
    {
        var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

        var lines = input.Split("\r\n");

        var numbers = lines[..^1]
            .Select(l => 
                l.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray())
            .ToArray();        
        
        var operators = lines[^1].Where(c => c != ' ');

        Console.WriteLine($"Part 1: {Part1(numbers, operators)}");

        Console.WriteLine($"Part 2: {Part2(lines)}");
    }

    private static double Part1(long[][] numbers, IEnumerable<char> operators) =>
        operators
            .Select((@operator, i) => Calculate(@operator, numbers.Select(n => n[i])))
            .Sum();

    private static long Part2(string[] lines)
    {
        var total = 0L;

        var operators = lines[^1];

        var @operator = operators[0];
        var operands = new List<long>();

        for (var i = 0; i < operators.Length; i++)
        {
            if (operators[i] != ' ')
            {
                @operator = operators[i];
            }

            var digits = string.Join("", lines[..^1].Select(n => n[i])).Trim();

            if (digits.Any())
            {
                operands.Add(int.Parse(digits));
            }
            else
            {
                total += Calculate(@operator, operands);
                operands = new List<long>();
            }
        }

        return Calculate(@operator, operands) + total;
    }

    private static long Calculate(char @operator, IEnumerable<long> operands) =>
        @operator switch
        {
            '+' => operands.Sum(),
            '*' => operands.Aggregate((o, a) => o * a),
            _ => throw new NotImplementedException()
        };
}