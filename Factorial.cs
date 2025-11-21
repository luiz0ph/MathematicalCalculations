namespace MathematicalCalculations
{
    public class NumberSequences
    {
        public static double Factorial(double number)
        {
            if (number == 1)
            {
                return 1;
            }

            return number * Factorial(number - 1);
        }

        public static double Fibonacci(int term)
        {
            if (term == 1 || term == 2) 
            {
                return 1;
            }

            return Fibonacci(term - 1) + Fibonacci(term - 2);
        }
    }
}