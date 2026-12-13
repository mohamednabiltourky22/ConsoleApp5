namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)

        {
            // c Currency  determines the currency format
            int X = 10;
            int Y = 20;

            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");

            //  p   Percentage
            int a = 100;
            int b= 200;

            Console.WriteLine($"Equation: {a} + {b} = {a + b:P}");



        }
    }
}
