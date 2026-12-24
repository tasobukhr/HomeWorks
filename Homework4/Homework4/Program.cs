namespace Homework4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            Console.Write("Enter radius: ");
            var radius = Convert.ToDouble(Console.ReadLine());

            var bigSide = radius * 2;
            var bigArea = bigSide * bigSide;

            var diagonal = radius * 2;
            var smallArea = diagonal * diagonal / 2;

            Console.WriteLine($"Difference: {bigArea - smallArea}");
            #endregion

            #region Task 2
            Console.Write("Enter symbols separated by space: ");
            var symbols = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var jackpot = true;
            for (var i = 1; i < symbols.Length; i++)
            {
                if (symbols[i] != symbols[0])
                {
                    jackpot = false;
                }
            }

            if (jackpot)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }
            #endregion

            #region Task 3
            Console.Write("Enter number of wins: ");
            var wins = int.Parse(Console.ReadLine());
            Console.Write("Enter number of draws: ");
            var draws = int.Parse(Console.ReadLine());
            Console.Write("Enter number of losses: ");
            var losses = int.Parse(Console.ReadLine());

            var points = wins * 3 + draws * 1 + losses * 0;
            Console.WriteLine($"Points: {points}");
            #endregion

            #region Task 4
            Console.Write("Enter hours for 7 days separated by space: ");
            var hours = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            var salary = 0;
            for (var i = 0; i < hours.Length; i++)
            {
                var dayPay = 0;
                if (hours[i] <= 8)
                {
                    dayPay = hours[i] * 10;
                }
                else
                {
                    dayPay = 8 * 10 + (hours[i] - 8) * 15;
                }

                if (i == 5 || i == 6)
                {
                    dayPay = dayPay * 2;
                }

                salary += dayPay;
            }
            Console.WriteLine($"Salary: {salary}");
            #endregion

            #region Task 5
            Console.Write("Enter results separated by space: ");
            var results = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            var betterDays = 0;
            for (var i = 1; i < results.Length; i++)
            {
                if (results[i] > results[i - 1])
                {
                    betterDays++;
                }
            }
            Console.WriteLine($"Days with progress: {betterDays}");
            #endregion

            #region Task 6
            string[] words = { "Hello", "World", "Programming", "communication" };

            Console.Write("Enter N: ");
            var n = int.Parse(Console.ReadLine());

            var longWords = words.Where(word => word.Length >= n).ToList();

            if (longWords.Count == 0)
            {
                Console.WriteLine("No elements found");
            }
            else
            {
                Console.WriteLine(string.Join(", ", longWords));
            }
            #endregion
        }
    }
    }
