
namespace ConsoleApp1
{
    internal class Calculator
    {
        public Calculator() : base()
        {
        }

        public double Sum(params double[] numbers)
        {
            double result = 0;

            foreach (var number in numbers)
            {
                result += number;
            }

            return result;
        {            
        }
    }
}
