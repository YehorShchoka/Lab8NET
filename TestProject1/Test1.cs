using Class1;

namespace TestProject1
{
    [TestClass]
    public class SeriesCalculatorTests
    {
        private SeriesCalculator _calculator;
        private const double Precision = 1e-6;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new SeriesCalculator();
        }

        [TestMethod]
        public void CalculateByLoop_WithValidX_ReturnsCorrectValue()
        {
            double x = Math.PI / 2;

            double result = _calculator.CalculateByLoop(x, 1000);

            double expected = _calculator.ExactFunction(x);
            Assert.AreEqual(expected, result, Precision, "Цикл: результат не відповідає очікуваному");
        }

        [TestMethod]
        public void CalculateByRecursion_WithValidX_ReturnsCorrectValue()
        {
            double x = Math.PI / 4;

            double result = _calculator.CalculateByRecursion(x, 1000);

            double expected = _calculator.ExactFunction(x);
            Assert.AreEqual(expected, result, Precision, "Рекурсія: результат не відповідає очікуваному");
        }

        [TestMethod]
        public void LoopAndRecursion_ReturnSameResult()
        {
            double x = Math.PI / 3;

            double loopResult = _calculator.CalculateByLoop(x, 500);
            double recursionResult = _calculator.CalculateByRecursion(x, 500);

            Assert.AreEqual(loopResult, recursionResult, Precision, "Цикл і рекурсія дають різні результати");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateByLoop_WithInvalidX_ThrowsException()
        {
            _calculator.CalculateByLoop(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateByRecursion_WithInvalidX_ThrowsException()
        {
            _calculator.CalculateByRecursion(Math.PI + 1);
        }

        [TestMethod]
        public void CalculateWithPrecision_ReturnsAccurateResult()
        {
            double x = Math.PI / 6;

            double result = _calculator.CalculateWithPrecision(x);

            double expected = _calculator.ExactFunction(x);
            Assert.AreEqual(expected, result, 1e-8, "Обчислення з точністю дало неправильний результат");
        }

        [TestMethod]
        public void ExactFunction_CalculatesCorrectly()
        {
            double x = Math.PI / 2;
            double expected = (Math.Pow(Math.PI, 2) * x - Math.PI * Math.Pow(x, 2)) / 8;

            double result = _calculator.ExactFunction(x);

            Assert.AreEqual(expected, result, 1e-10, "Точна функція обчислена неправильно");
        }
    }
}