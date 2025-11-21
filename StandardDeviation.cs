namespace MathematicalCalculations
{
    public class StandardDeviation
    {
        public static double calculate(List<double> numbers)
        {
            List<double> res1 = new List<double>();
            double Ma = numbers.Average();
            
            foreach (double number in numbers)
            {
                double res = Math.Pow((number - Ma), 2);
                res1.Add(res);
            }

            double Mres1 = res1.Average();
            double dp = Math.Sqrt(Mres1);
            
            return dp;
        }
    }
}