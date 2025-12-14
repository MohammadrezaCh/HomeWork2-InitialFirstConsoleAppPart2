using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefOut
{
    public class Statistics
    {
        public void AnalyzeNumbers(int number,ref int number2,out int number3)
        {
            number3 = number + number2;
            number2 = (int)Math.Pow(number2, 2);
            Console.WriteLine($"Your First Number is : {number}");
        }
    }
}
