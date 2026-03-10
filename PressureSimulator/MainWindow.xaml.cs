using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using OxyPlot;
using OxyPlot.Series;
using PressureSimulator.Models;
using PressureSimulator.Windows;

namespace PressureSimulator
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private PlotModel plotModel;
        private LineSeries lineSeries;
        private List<double> pressureValues = new List<double>();
        private DateTime startTime;
        private Random random = new Random();

        private int emulationMode = 1; // 1 - статика, 2 - шаг, 3 - случайное значение
        private double staticValue = 150; 
        private double stepValue = 1;
        private double maxValue = 200;
        private double currentValue = 150;
        private bool increasing = true; // true - рост, false - падение

        public MainWindow()
        {
            InitializeComponent();

            // Загружаем настройки из JSON
            LoadSettings();

            // Настраиваем график
            SetupPlot();

            // Настраиваем таймер
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void SetupPlot()
        {
            plotModel = new PlotModel();
            lineSeries = new LineSeries
            {
                Title = "Давление",
                Color = OxyColors.Red,
                StrokeThickness = 2
            };

            plotModel.Series.Add(lineSeries);
            PressurePlot.Model = plotModel;
        }

        private void LoadSettings()
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                if (System.IO.File.Exists(path))
                {
                    string json = System.IO.File.ReadAllText(path);
                    var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);

                    emulationMode = settings.Mode;
                    staticValue = settings.StaticValue;
                    stepValue = settings.StepValue;
                    maxValue = settings.MaxValue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки настроек: {ex.Message}");
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            double newValue = GeneratePressureValue();
            pressureValues.Add(newValue);
            double seconds = (DateTime.Now - startTime).TotalSeconds;
            lineSeries.Points.Add(new DataPoint(seconds, newValue)); // x - время, y - давление
            PressurePlot.InvalidatePlot(true);
            CurrentPressureText.Text = $"Текущее давление: {newValue:F1}";
        }

        private double GeneratePressureValue()
        {
            switch (emulationMode)
            {
                case 1: // Статика
                    return staticValue;

                case 2: // Шаг
                    currentValue += increasing ? stepValue : -stepValue;

                    // Меняем направление если дошли до границ
                    if (currentValue >= maxValue) increasing = false;
                    if (currentValue <= 0) increasing = true;

                    return currentValue;

                case 3: // Случайное
                    return random.NextDouble() * maxValue;

                default:
                    return 150;
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            pressureValues.Clear();
            lineSeries.Points.Clear();

            startTime = DateTime.Now;
            currentValue = staticValue;
            increasing = true;
            timer.Start();

            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
            StatusText.Text = "Идет запись...";
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();

            SaveToDatabase();

            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
            StatusText.Text = "Запись остановлена";
        }

        private void SaveToDatabase()
        {
            try
            {
                if (pressureValues.Count == 0) return;

                using (var db = new LiteDB.LiteDatabase("pressure.db"))
                {
                    var collection = db.GetCollection<PressureData>("tests");

                    var data = new PressureData
                    {
                        TestName = $"Тест {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                        StartTime = startTime,
                        EndTime = DateTime.Now,
                        Values = new List<double>(pressureValues),
                        Mode = emulationMode.ToString()
                    };

                    collection.Insert(data);
                }

                StatusText.Text = "Данные сохранены";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();

            LoadSettings();
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var historyWindow = new HistoryWindow();
            historyWindow.Owner = this;
            historyWindow.ShowDialog();
        }
    }
}