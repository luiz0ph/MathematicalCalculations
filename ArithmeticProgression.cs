namespace MathematicalCalculations
{
    public class ArithmeticProgression
    {
        public static double GeneralTerm(double a1, int n, double r)
        {
            // an = a1 + (n - 1) * r

            double an = a1 + (n - 1) * r;
            return an;
        }

        public static double GeneralTerm(List<double> numbers, int n)
        {
            double r = numbers[1] - numbers[0];
            double an = numbers[0] + (n - 1) * r;
            return an;
        }

        public static double Sum(double a1, double an, int n)
        {
            // Sn = ((a1 + an) * n) / 2

            double sn = ((a1 + an) * n) / 2;
            return sn;
        }

        public static double Sum(List<double> numbers, int n)
        {
            double an = GeneralTerm(numbers, n);
            double sn = ((numbers[0] + an) * n) / 2;

            return sn;
        }
    }
}