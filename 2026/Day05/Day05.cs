namespace Day05
{
    internal static class Day04
    {
        private static void Main(string[] args)
        {
            var input = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "input.txt"));
            var buttons = input.Split(" ").Select(x => x[1..^1]).ToArray();

            Console.WriteLine(Part1(buttons));
            Console.WriteLine(Part2(buttons));
        }

        private static int Part1(string[] buttons)
        {
            var possibleValues = new HashSet<string> { "0" };

            FindAllNumbersFromThreePresses("0", new Stack<string>(), possibleValues, buttons);

            return possibleValues.Select(int.Parse).Sum();
        }

        private static int Part2(string[] buttons)
        {
            var possibleValues = new HashSet<string> { "0" };

            FindAllNumbers("0", possibleValues, buttons);

            return possibleValues.Select(int.Parse).Sum();
        }

        private static void FindAllNumbersFromThreePresses(
            string value, 
            Stack<string> presses, 
            HashSet<string> possibleValues,
            string[] buttons)
        {
            foreach (var button in buttons)
            {
                var newValue = PressButton(value, button);
                possibleValues.Add(newValue);
                presses.Push(button);

                if (presses.Count < 3)
                {
                    FindAllNumbersFromThreePresses(newValue, presses, possibleValues, buttons);
                }

                presses.Pop();
            }
        }

        private static void FindAllNumbers(
            string value,
            HashSet<string> possibleValues,
            string[] buttons)
        {
            foreach (var button in buttons)
            {
                var newValue = PressButton(value, button);

                if (possibleValues.Contains(newValue) || newValue.Length > 4)
                {
                    continue;
                }

                possibleValues.Add(newValue);

                FindAllNumbers(newValue, possibleValues, buttons);
            }
        }

        private static string PressButton(string value, string button)
        {
            if (button == "bksp")
            {
                return value.Length == 1 ? "0" : value[..^1];
            }

            if (button == "oct")
            {
                var intValue = int.Parse(value);
                return Convert.ToString(intValue, 8);
            }

            if (button.Contains("->"))
            {
                var values = button.Split("->");
                return value.Replace(values[0], values[1]);
            }

            if (button.StartsWith('/'))
            {
                var operand = button.Replace("/", "");
                return (int.Parse(value) / int.Parse(operand)).ToString();
            }

            if (button.StartsWith('*'))
            {
                var operand = button.Replace("*", "");
                return (int.Parse(value) * int.Parse(operand)).ToString();
            }

            return value == "0" ? button : value + button;
        }
    }
}
