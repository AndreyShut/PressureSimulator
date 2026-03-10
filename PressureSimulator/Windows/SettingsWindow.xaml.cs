using System;
using System.Windows;
using Newtonsoft.Json;

namespace PressureSimulator.Windows
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();

            // Загружаем текущие настройки
            LoadCurrentSettings();

            // По умолчанию выбран первый режим
            StaticMode.IsChecked = true;
            UpdateVisibility();
        }

        private void LoadCurrentSettings()
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                if (System.IO.File.Exists(path))
                {
                    string json = System.IO.File.ReadAllText(path);
                    dynamic settings = JsonConvert.DeserializeObject(json);

                    // Устанавливаем режим
                    int mode = settings.Mode;
                    switch (mode)
                    {
                        case 1:
                            StaticMode.IsChecked = true;
                            break;
                        case 2:
                            StepMode.IsChecked = true;
                            break;
                        case 3:
                            RandomMode.IsChecked = true;
                            break;
                    }

                    // Устанавливаем значения
                    StaticValueBox.Text = settings.StaticValue.ToString();
                    StepValueBox.Text = settings.StepValue.ToString();
                    MaxValueBox.Text = settings.MaxValue.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в файле настроек!: {ex.Message}");
            }

            UpdateVisibility();
        }

        private void Mode_Checked(object sender, RoutedEventArgs e)
        {
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            if (StaticMode.IsChecked == true)
            {
                StaticLabel.Visibility = Visibility.Visible;
                StaticValueBox.Visibility = Visibility.Visible;
                StepLabel.Visibility = Visibility.Collapsed;
                StepValueBox.Visibility = Visibility.Collapsed;
                MaxLabel.Visibility = Visibility.Collapsed;
                MaxValueBox.Visibility = Visibility.Collapsed;
            }
            else if (StepMode.IsChecked == true)
            {
                StaticLabel.Visibility = Visibility.Collapsed;
                StaticValueBox.Visibility = Visibility.Collapsed;
                StepLabel.Visibility = Visibility.Visible;
                StepValueBox.Visibility = Visibility.Visible;
                MaxLabel.Visibility = Visibility.Visible;
                MaxValueBox.Visibility = Visibility.Visible;
            }
            else if (RandomMode.IsChecked == true)
            {
                StaticLabel.Visibility = Visibility.Collapsed;
                StaticValueBox.Visibility = Visibility.Collapsed;
                StepLabel.Visibility = Visibility.Collapsed;
                StepValueBox.Visibility = Visibility.Collapsed;
                MaxLabel.Visibility = Visibility.Visible;
                MaxValueBox.Visibility = Visibility.Visible;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int mode = 1;
                if (StaticMode.IsChecked == true) mode = 1;
                else if (StepMode.IsChecked == true) mode = 2;
                else if (RandomMode.IsChecked == true) mode = 3;

                var settings = new
                {
                    Mode = mode,
                    StaticValue = double.Parse(StaticValueBox.Text),
                    StepValue = double.Parse(StepValueBox.Text),
                    MaxValue = double.Parse(MaxValueBox.Text)
                };

                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
                System.IO.File.WriteAllText(path, json);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}. Проверьте правильность ввода чисел.");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}