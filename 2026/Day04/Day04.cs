namespace Day04
{
    internal static class Day04
    {
        private static void Main(string[] args)
        {
            var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

            var lines = input.Split(Environment.NewLine);

            Console.WriteLine(Part1(lines));
            Console.WriteLine(Part1(input.Replace(Environment.NewLine, "")));
        }

        private static int Part1(params string[] lines)
        {
            var total = 0;

            foreach (var line in lines)
            {
                var n = 1;

                while (n < line.Length)
                {
                    if (IsMinimumInstructionLength(line, n))
                    {
                        break;
                    } 

                    n++;
                }

                total += n;
            }

            return total;
        }


        private static bool IsMinimumInstructionLength(string line, int n)
        {
            for (var i = 0; i < n; i++)
            {
                var offset = i;
                var group = line.Where((c, j) => (j + offset) % n == 0 && c != '?');

                if (group.Distinct().Count() > 1)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
