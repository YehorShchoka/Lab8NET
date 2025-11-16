using System.ComponentModel;
using System.Windows;
using Class1;
using LiveCharts;

namespace Lab8
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private SeriesCalculator _calculator;
        private ChartValues<double> _loopValues;
        private ChartValues<double> _recursionValues;
        private ChartValues<double> _exactValues;

        public ChartValues<double> LoopValues
        {
            get => _loopValues;
            set { _loopValues = value; OnPropertyChanged(nameof(LoopValues)); }
        }

        public ChartValues<double> RecursionValues
        {
            get => _recursionValues;
            set { _recursionValues = value; OnPropertyChanged(nameof(RecursionValues)); }
        }

        public ChartValues<double> ExactValues
        {
            get => _exactValues;
            set { _exactValues = value; OnPropertyChanged(nameof(ExactValues)); }
        }

        public MainWindow()
        {
            InitializeComponent();
            _calculator = new SeriesCalculator();
            DataContext = this;

            LoopValues = new ChartValues<double>();
            RecursionValues = new ChartValues<double>();
            ExactValues = new ChartValues<double>();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double startX = double.Parse(StartXTextBox.Text);
                double endX = double.Parse(EndXTextBox.Text);
                double step = double.Parse(StepTextBox.Text);
                int terms = 100;

                if (startX <= 0 || endX >= Math.PI)
                    throw new ArgumentException("x повинен бути в діапазоні (0, π)");

                LoopValues.Clear();
                RecursionValues.Clear();
                ExactValues.Clear();

                var results = new List<CalculationResult>();

                for (double x = startX; x <= endX; x += step)
                {
                    double loopResult = _calculator.CalculateByLoop(x, terms);
                    double recursionResult = _calculator.CalculateByRecursion(x, terms);
                    double exactValue = _calculator.ExactFunction(x);

                    results.Add(new CalculationResult
                    {
                        X = x,
                        LoopResult = loopResult,
                        RecursionResult = recursionResult,
                        ExactValue = exactValue,
                        LoopError = Math.Abs(loopResult - exactValue),
                        RecursionError = Math.Abs(recursionResult - exactValue)
                    });

                    LoopValues.Add(loopResult);
                    RecursionValues.Add(recursionResult);
                    ExactValues.Add(exactValue);
                }

                ResultsDataGrid.ItemsSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class CalculationResult
    {
        public double X { get; set; }
        public double LoopResult { get; set; }
        public double RecursionResult { get; set; }
        public double ExactValue { get; set; }
        public double LoopError { get; set; }
        public double RecursionError { get; set; }
    }
}