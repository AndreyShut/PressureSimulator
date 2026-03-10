using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiteDB;
using OxyPlot;
using OxyPlot.Series;
using PressureSimulator.Models;

namespace PressureSimulator.Windows
{
    public partial class HistoryWindow : Window
    {
        private List<PressureData> allTests;

        public HistoryWindow()
        {
            InitializeComponent();
            LoadTests();
        }

        private void LoadTests()
        {
            try
            {
                using (var db = new LiteDatabase("pressure.db"))
                {
                    var collection = db.GetCollection<PressureData>("tests");
                    allTests = collection.FindAll().ToList();

                    // Сортируем по умолчанию
                    allTests = allTests.OrderByDescending(x => x.StartTime).ToList();
                    TestsList.ItemsSource = allTests;
                    TestsList.DisplayMemberPath = "TestName";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (allTests == null) return;

            switch (SortBox.SelectedIndex)
            {
                case 0: // по дате (новые)
                    allTests = allTests.OrderByDescending(x => x.StartTime).ToList();
                    break;
                case 1: // по дате (старые)
                    allTests = allTests.OrderBy(x => x.StartTime).ToList();
                    break;
                case 2: // по названию
                    allTests = allTests.OrderBy(x => x.TestName).ToList();
                    break;
            }

            TestsList.ItemsSource = null;
            TestsList.ItemsSource = allTests;
        }

        private void TestsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = TestsList.SelectedItem as PressureData;
            if (selected == null) return;

            // Показываем информацию
            TestNameText.Text = selected.TestName;
            StartTimeText.Text = selected.StartTime.ToString("dd.MM.yyyy HH:mm:ss");
            EndTimeText.Text = selected.EndTime.ToString("dd.MM.yyyy HH:mm:ss");

            // Строим график
            ShowGraph(selected);
        }

        private void ShowGraph(PressureData data)
        {
            var model = new PlotModel();
            var series = new LineSeries
            {
                Title = "Давление",
                Color = OxyColors.Red,
                StrokeThickness = 2
            };

            // Добавляем точки (X - секунды от начала)
            for (int i = 0; i < data.Values.Count; i++)
            {
                series.Points.Add(new DataPoint(i, data.Values[i]));
            }

            model.Series.Add(series);
            HistoryPlot.Model = model;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}