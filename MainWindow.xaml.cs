using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace OrderManagementWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTestData();
        }

        private void LoadTestData()
        {
            var points = new List<TradingPoint>
            {
                new TradingPoint { Id = 1, Name = "Универмаг Центральный", Type = "Универмаг" },
                new TradingPoint { Id = 2, Name = "Магазин Продукты", Type = "Магазин" },
                new TradingPoint { Id = 3, Name = "Киоск Газеты", Type = "Киоск" }
            };

            PointsList.ItemsSource = points;
        }

        private void TestButton_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = $"Кнопка нажата: {DateTime.Now:HH:mm:ss}";
            MessageBox.Show("Система работает!", "Успех");
        }
    }

    public class TradingPoint
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
    }
}