namespace MathematicalCalculations
{
    public class Pitagoras
    {
        public static double? calculate(double? cathet1, double? cathet2, double? hypotenuse)
        {
            if (cathet1 == null && cathet2 == null && hypotenuse == null)
            {
                return null;
            }

            if (cathet1 != null && cathet2 != null)
            {
                double x = Math.Sqrt((Math.Pow((double)cathet1, 2) + Math.Pow((double)cathet2, 2)));
                return x;
            }

            if (cathet1 != null && hypotenuse != null)
            {
                double x = Math.Sqrt((Math.Pow((double)hypotenuse, 2) - Math.Pow((double)cathet1, 2)));
                return x;
            }

            if (cathet2 != null && hypotenuse != null)
            {
                double x = Math.Sqrt((Math.Pow((double)hypotenuse, 2) - Math.Pow((double)cathet2, 2)));
                return x;
            }

            return null;
        }
    }
}