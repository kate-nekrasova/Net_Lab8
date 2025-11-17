using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;
using System;
using System.Windows;
using Net_Lab8;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Створюємо таблицю та отримуємо дані
                var tabul = new Tabul();
                tabul.GetList(
                    Convert.ToDouble(xn.Text),
                    Convert.ToDouble(xk.Text),
                    Convert.ToDouble(h.Text)
                );

                // Очищаємо ListBox
                listBox.Items.Clear();

                // Виводимо результати в таблицю
                foreach (var p in tabul.points)
                {
                    listBox.Items.Add(
                        $"x = {Math.Round(p.X, 2)}   " +
                        $"y = {Math.Round(p.Y, 3)}   " +
                        $"Цикл = {Math.Round(p.Y_cikl, 3)}   " +
                        $"Рекурсія = {Math.Round(p.Y_rek, 3)}"
                    );
                }

                // Створюємо колекції значень для графіків
                var iterativeValues = new ChartValues<ObservablePoint>();
                var recursiveValues = new ChartValues<ObservablePoint>();
                var exactValues = new ChartValues<ObservablePoint>();

                // Заповнюємо колекції даними з таблиці
                foreach (var p in tabul.points)
                {
                    iterativeValues.Add(new ObservablePoint(p.X, p.Y_cikl));
                    recursiveValues.Add(new ObservablePoint(p.X, p.Y_rek));
                    exactValues.Add(new ObservablePoint(p.X, p.Y));
                }

                // Створюємо серії (лінії)
                var iterativeSeries = new LineSeries
                {
                    Title = "Цикл",
                    Values = iterativeValues,
                    PointGeometrySize = 6,
                    Fill = System.Windows.Media.Brushes.Transparent
                };

                var recursiveSeries = new LineSeries
                {
                    Title = "Рекурсія",
                    Values = recursiveValues,
                    PointGeometrySize = 6,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = System.Windows.Media.Brushes.Red
                };

                var exactSeries = new LineSeries
                {
                    Title = "Точне (Math.Sin)",
                    Values = exactValues,
                    PointGeometrySize = 0,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = System.Windows.Media.Brushes.Gray,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection() { 3, 3 }
                };

                // Додаємо всі серії на графік
                ResultsChart.Series = new SeriesCollection
                {
                    iterativeSeries,
                    recursiveSeries,
                    exactSeries
                };

            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка введення", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
