namespace MathematicalCalculations
{
    public class StatisticsCalculator
    {
        public static double Mean(List<double> numbers)
        {
            double sum = 0;
            foreach(double number in numbers)
            {
                sum += number;
            }

            return sum / numbers.Count;
        }

        public static double Mode(List<double> numbers)
        {
            List<List<double>> listNumbers = new List<List<double>>();
            numbers.Sort();

            foreach (double number in numbers)
            {
                if (listNumbers.Count <= 0)
                {
                    List<double> newList = new List<double>() { number };
                    listNumbers.Add(newList);
                    continue;
                }

                for (int i = 0; i < listNumbers.Count; i++)
                {
                    List<double> list = listNumbers[i];

                    if (number == list[0])
                    {
                        list.Add(number);
                        break;
                    }
                    else if (i == listNumbers.Count - 1)
                    {
                        List<double> newList = new List<double>() { number };
                        listNumbers.Add(newList);
                        break;
                    }
                }

            }

            double numberMode = 0;
            int length = 0;

            foreach (List<double> list in listNumbers)
            {
                if (list.Count > length)
                {
                    length = list.Count;
                    numberMode = list[0];
                }
            }

            return numberMode;
        }

        public static double Median(List<double> numbers)
        {
            numbers.Sort();
            int mid = 0;

            if (numbers.Count % 2 != 0)
            {
                mid = numbers.Count / 2;
                return numbers[mid];
            }


            mid = (numbers.Count / 2) - 1;
            return (numbers[mid] + numbers[mid + 1]) / 2;
        }
    }
}