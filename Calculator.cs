namespace MathematicalCalculations
{
    public class Calculator
    {
        public static double sum(double a, double b)
        {
            return a + b;
        }

        public static double sub(double a, double b)
        {
            return a - b;
        }

        public static double mult(double a, double b)
        {
            return a * b;
        }

        public static double? div(double a, double b)
        {
            if (b == 0)
            {
                return null;
            }

            return a / b;
        }

        public static void MultiplicationTable(int number)
        {
            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine($"{number} X {i} = {number * i}");
            }
        }
    }
}