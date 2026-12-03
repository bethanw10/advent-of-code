using Utilities;

namespace Day03
{
    internal static class Day03
    {
        private const char TREE = '#';

        public static void Main(string[] args)
        {
            var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));

            Console.WriteLine(Part1(input));
            Console.WriteLine(Part2(input));
        }

        private static int Part1(string input)
        {
            var grid = Point.ToPointDictionary(input);

            var maxX = grid.Max(point => point.Key.X);
            var maxY = grid.Max(point => point.Key.Y);

            var numSquares = 0;

            foreach (var ((x, y), _) in grid.Where(g => g.Value == TREE))
            {
                var maxSquare = Math.Min(maxX - x, maxY - y);

                for (var d = 1; d < maxSquare + 1; d++)
                {
                    var topRight = new Point(x + d, y);
                    var bottomRight = new Point(x + d, y + d);
                    var bottomLeft = new Point(x, y + d);

                    if (grid[topRight] == TREE &&
                        grid[bottomRight] == TREE &&
                        grid[bottomLeft] == TREE)
                    {
                        numSquares++;
                    }
                }
            }

            return numSquares;
        }

        private static int Part2(string input)
        {
            var grid = Point.ToPointDictionary(input);

            var maxX = grid.Max(point => point.Key.X);
            var maxY = grid.Max(point => point.Key.Y);

            var numSquares = 0;

            foreach (var (x, y) in grid.Keys)
            {
                var maxSquareSize = Math.Min(maxX - x, maxY - y);

                for (var size = 1; size < maxSquareSize + 1; size++)
                {
                    for (var rot = 0; rot < size; rot++)
                    {
                        var topLeft = new Point(x + rot, y);
                        var topRight = new Point(x + size, y + rot);
                        var bottomRight = new Point(x + size - rot, y + size);
                        var bottomLeft = new Point(x, y + size - rot);

                        if (grid.GetValueOrDefault(topLeft) == TREE &&
                            grid.GetValueOrDefault(topRight) == TREE &&
                            grid.GetValueOrDefault(bottomLeft) == TREE &&
                            grid.GetValueOrDefault(bottomRight) == TREE)
                        {
                            numSquares++;
                        }
                    }
                }
            }

            return numSquares;
        }
    }
}
