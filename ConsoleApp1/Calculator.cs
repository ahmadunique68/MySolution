
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public Calculator() :base()
        {            
        }

        public double Multiply(params double[] numbers)
        {
            double result = 1;

            foreach (double number in numbers)
            {
                result *= number;
            }

            return result;
        }

        public double Multiply2(params double[] numbers)
        {
            double result = 1;

            foreach (double number in numbers)
            {
                result *= number;
            }

            return result;
        }

        public double Sum(params double[] numbers)
        {
            double result = 0;

            foreach (double number in numbers)
            {
                result += number;
            }

            return result;
        }

        public double Sum2(params double[] numbers)
        {
            double result = 0;

            foreach (double number in numbers)
            {
                result += number;
            }

            /////

            return result;
        }
    }
}
