namespace Pract8._1
{
    public class Program
    {
        delegate double Del(double x);

        public static double FirstFuntion(double x)
        {
            return Math.Pow(Math.Sin(x), 2);
        }

        public static double LastFuntion(double x)
        {
            return 1 - 2 * Math.Sin(x);
        }
        static void Main(string[] args)
        {
            Console.Write("Enter the number x: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("You had to enter a number.");
                return;
            }

            if (!double.TryParse(input, out double x))
            {
                Console.WriteLine("Not a number entered.");
                return;
            }

            Del f;

            if (x > 0)
            {
                f = new Del(FirstFuntion);
            }
            else
            {
                f = new Del(LastFuntion);
            }

            double result = f(x);
            Console.WriteLine($"F({x}) = {result}");

            Console.ReadKey();

        }
    }
}
