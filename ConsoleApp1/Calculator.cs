
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public Calculator() :base()
        {            
        }

        public double Subtrack(params double[] numbers)
        {
            double result = numbers[0];

            for (int i = 1; i <= numbers.Length -1; i++)
            {
                result -= numbers[i];
            }

            return result;
        }
    }
}
