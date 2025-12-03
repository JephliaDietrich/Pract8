namespace Pract8._3
{
    class Program
    {
        delegate double CalcDel(double a, double b);

        static double Add(double a, double b) => a + b;
        static double Sub(double a, double b) => a - b;
        static double Mul(double a, double b) => a * b;
        static double Div(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: division by zero.");
                return 0;
            }
            return a / b;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Enter the first number: ");
            string? s1 = Console.ReadLine();

            Console.Write("Enter the second number: ");
            string? s2 = Console.ReadLine();

            Console.Write("Enter the transaction (+, -, *, /): ");
            string? op = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(s1) ||
                string.IsNullOrWhiteSpace(s2) ||
                string.IsNullOrWhiteSpace(op))
            {
                Console.WriteLine("You need to enter numbers and an operation.");
                return;
            }

            if (!double.TryParse(s1, out double a) ||
                !double.TryParse(s2, out double b))
            {
                Console.WriteLine("Error: incorrect numbers entered.");
                return;
            }

            CalcDel del;

            switch (op)
            {
                case "+": del = Add; break;
                case "-": del = Sub; break;
                case "*": del = Mul; break;
                case "/": del = Div; break;
                default:
                    Console.WriteLine("Unknown operation.");
                    return;
            }

            double result = del(a, b);
            Console.WriteLine($"Result: {result}");

            Console.ReadKey();
        }
    }
}
