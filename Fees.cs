namespace MathematicalCalculations
{
    public class Fees
    {
        public static double CompoundInterest(double c, double i, int t)
        {
            // M = C(1+i)^t

            double m = c * Math.Pow((1 + (i / 100)), t);
            return m;
        }

        public static double SimpleInterest(double c, double i, int t)
        {
            // J = C * i * t

            double j = c * (i / 100) * t;
            return j + c;
        }
    }
}