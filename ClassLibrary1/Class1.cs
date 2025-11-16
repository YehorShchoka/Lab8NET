namespace Class1
{
    public class SeriesCalculator
    {
        public double CalculateByLoop(double x, int terms = 100)
        {
            if (x <= 0 || x >= Math.PI)
                throw new ArgumentException("x повинен бути в діапазоні (0, π)");

            double sum = 0;
            for (int n = 1; n <= terms; n++)
            {
                double term = Math.Sin((2 * n - 1) * x) / Math.Pow(2 * n - 1, 3);
                sum += term;
            }
            return sum;
        }

        public double CalculateByRecursion(double x, int terms = 100)
        {
            if (x <= 0 || x >= Math.PI)
                throw new ArgumentException("x повинен бути в діапазоні (0, π)");

            return RecursiveSum(x, 1, terms, 0);
        }

        private double RecursiveSum(double x, int currentN, int maxN, double currentSum)
        {
            if (currentN > maxN)
                return currentSum;

            double term = Math.Sin((2 * currentN - 1) * x) / Math.Pow(2 * currentN - 1, 3);
            return RecursiveSum(x, currentN + 1, maxN, currentSum + term);
        }

        public double ExactFunction(double x)
        {
            if (x <= 0 || x >= Math.PI)
                throw new ArgumentException("x повинен бути в діапазоні (0, π)");

            return (Math.Pow(Math.PI, 2) * x - Math.PI * Math.Pow(x, 2)) / 8;
        }

        public double CalculateWithPrecision(double x, double precision = 1e-10)
        {
            if (x <= 0 || x >= Math.PI)
                throw new ArgumentException("x повинен бути в діапазоні (0, π)");

            double sum = 0;
            double previousSum = 0;
            int n = 1;

            do
            {
                previousSum = sum;
                double term = Math.Sin((2 * n - 1) * x) / Math.Pow(2 * n - 1, 3);
                sum += term;
                n++;
            } while (Math.Abs(sum - previousSum) > precision && n < 10000);

            return sum;
        }
    }
}