namespace ArrayAnaliz
{
    internal class Program
    {
        static void Main(string[] args)
        
        {
            Console.WriteLine("Please enter length of the array : ");
            int.TryParse(Console.ReadLine(),out int length);
            int[] array= new int[length];
            int max = 0;
            double average = 0.0;
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine("Enter number : ");
                array[i]= int.Parse(Console.ReadLine());
            }

            ArrayAnalyzer arrayAnalyzer = new ArrayAnalyzer();
            arrayAnalyzer.AnalyzeArray(array, ref max, out average);
            Console.WriteLine($"Max is : {max}");
            Console.WriteLine($"Average is : {average}");
        }
    }
}
