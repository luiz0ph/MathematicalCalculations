namespace MathematicalCalculations
{
    public class Bhaskara
    {
        public static (double x1, double x2)? calculate(double a, double b, double c)
        {
            if (a == 0)
            {
                return null;
            }
            
            double delta = (b * b) - 4 * a * c;

            if (delta < 0)
            {
                return null;
            }

            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

            return (x1, x2);
        }

        public static (double x1, double x2)? calculate(string formula)
        {
            
            return (0, 0);
        }
    }
}