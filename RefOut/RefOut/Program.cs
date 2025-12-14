namespace RefOut
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter 3 numbers : ");
            int number =int.Parse(Console.ReadLine());
            int number2 = int.Parse(Console.ReadLine());
            int number3= int.Parse(Console.ReadLine());
            Console.WriteLine($"you enter {number} and {number2} and {number3} numbers");
            Statistics s = new Statistics();
            s.AnalyzeNumbers(number, ref number2, out number3);
            Console.WriteLine($"after change your numbers is {number} and {number2} and {number3}");

        }
    }
}
