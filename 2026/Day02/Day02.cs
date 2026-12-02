using static System.Net.Mime.MediaTypeNames;

namespace Day02
{
    internal static class Day02
    {
        private const string COLOURS = "roygbv";

        private static void Main(string[] args)
        {
            var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));
            
            Console.WriteLine(Part1(input));
            Console.WriteLine(Part2(input));
        }

        private static int Part1(string input)
        {
            var prev = 0;
            var totalDistance = 0;

            foreach (var ch in input)
            {
                var next = COLOURS.IndexOf(ch);

                totalDistance += Distance(next, prev);

                prev = next;
            }

            return totalDistance;
        }

        private static int Distance(int next, int prev)
        {
            var diff = next - prev;

            return diff switch
            {
                0 => COLOURS.Length,
                > 0 => diff,
                < 0 => COLOURS.Length + diff
            };
        }

        private static int Part2(string input)
        {
            var chars = input.ToCharArray();

            var prev = 0;
            var totalDistance = 0;

            while (chars.Length > 0)
            {
                var nextChar = chars.MaxBy(c => Distance(COLOURS.IndexOf(c), prev));
                var next = COLOURS.IndexOf(nextChar);

                totalDistance += Distance(next, prev);

                var num = chars.Count(i => i == COLOURS[next]);

                totalDistance += (num - 1) * COLOURS.Length;

                chars = chars.Where(i => i != COLOURS[next]).ToArray();

                prev = next;
            }

            return totalDistance;
        }

        private static int Part2a(string input)
        {
            var chars = input.ToCharArray();

            var prev = 0;
            var totalDistance = 0;

            var order = "rvbgyo";

            foreach (var c in order)
            {
                
            }

            var num = chars.Count(i => i == COLOURS[prev]);

            totalDistance += (num - 1) * COLOURS.Length;

            chars = chars.Where(i => i != COLOURS[prev]).ToArray();

            return totalDistance;
        }
    }
}
