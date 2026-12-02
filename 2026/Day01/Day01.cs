namespace Day01
{
    internal static class Day01
    {
        private static void Main(string[] args)
        {
            var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

            var lines = input.Split();

            Console.WriteLine(Part1(lines));
            Console.WriteLine(Part2(lines));
        }

        private static int Part1(string[] lines)
        {
            var counts = new Dictionary<string, int>();

            foreach (var line in lines)
            {
                counts.TryAdd(line, 0);
                counts[line]++;
            }

            return counts
                .OrderByDescending(c => c.Value)
                .Take(3)
                .Select(n => int.Parse(n.Key))
                .Aggregate((i, acc) => i * acc);
        }

        private static int Part2(string[] lines)
        {
            var counts = new Dictionary<string, int>();

            foreach (var line in lines)
            {
                counts.TryAdd(line, 0);
                counts[line]++;
            }

            return counts
                .OrderBy(c => c.Value)
                .Take(3)
                .Select(n => int.Parse(n.Key))
                .Aggregate((i, acc) => i * acc);
        }
    }
}
