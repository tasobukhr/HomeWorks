namespace Homework2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            
            Console.Write("Write a number: ");
            var number1 = int.Parse(Console.ReadLine());

            if (number1 % 5 == 0)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("NO");
            }


            #endregion

            #region Task 2 

            Console.Write("Enter X: ");
                var x = int.Parse(Console.ReadLine());
            Console.Write("Enter Y: ");
                var y = int.Parse(Console.ReadLine());

            var bigger = y;
            var smaller = x;

            if (x>y)
            {
                bigger = x;
                smaller = y;
            }
            Console.WriteLine($"x + y = {x + y}");
            Console.WriteLine($"x - y = {bigger - smaller}");
            Console.WriteLine($"x * y = {x * y}");
            
            if (smaller == 0)
            {
                Console.WriteLine("x / y = Not Allowed To Divide By Zero");
            }
            else
            {
                Console.WriteLine($"x / y = {bigger / smaller}");
            }

            #endregion

            #region Task 3

            Console.Write("Enter a: ");
            var a = int.Parse(Console.ReadLine());
            Console.Write("Enter b: ");
            var b = int.Parse(Console.ReadLine());

            Console.WriteLine($"Before swap: a = {a}, b = {b}");
            var temp = a;
            a = b;
            b = temp;

            Console.WriteLine($"After swap: a = {a}, b = {b}");

            #endregion

            #region Task 4

            Console.Write("Enter a number: ");
            var number4 = int.Parse(Console.ReadLine());

            for (var i = 1; i <=9; i++)
            {
                Console.WriteLine($"{number4} * {i} = {number4 * i}");
            }

            #endregion

            #region Task 5

            Console.Write("Enter n: ");
            var n = int.Parse(Console.ReadLine());

            for (var i = 1; i <= n; i++) 
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i * i);
                }
            }

            #endregion
        }
    }
}