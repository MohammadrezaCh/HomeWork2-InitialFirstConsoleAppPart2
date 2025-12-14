using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayAnaliz
{
    public class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] array, ref int max, out double average)
        {
            if (array.Length == 0)
            {
                max = 0;
                average = 0.0;
            }
            else
            {
                max = array.Max();
                average = array.Average();
            }
        }
    }
}
