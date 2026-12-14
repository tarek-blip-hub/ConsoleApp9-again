namespace ConsoleApp9_again
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.Write("Choose operation (+, -, *, /): ");
            char op = char.Parse(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine($"Result : {num1 + num2}");
                    break;

                case '-':
                    Console.WriteLine($"Result : {num1 - num2}");
                    break;

                case '*':
                    Console.WriteLine($"Result : {num1 * num2}");
                    break;

                case '/':
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error can not divide by Zero");
                    }
                    else
                    {
                        Console.WriteLine($"Result : {num1 / num2}");
                    }
                    break;

                default:
                    Console.WriteLine("invalid operation.");
                    break;
            }
        }
    }
}
