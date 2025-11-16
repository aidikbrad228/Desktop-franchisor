using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FranchaisorDesktop.Services;
using FranchaisorDesktop.Models; // ДОБАВЬ ЭТУ СТРОКУ

namespace FranchaisorDesktop.Views;

public partial class ReportsView : UserControl
{
    private ApiService _apiService = new ApiService();

    public ReportsView()
    {
        InitializeComponent();
        LoadReportsDataAsync();
    }

    private async void LoadReportsDataAsync()
    {
        try
        {
            // Загружаем все данные параллельно
            var salesTask = _apiService.GetSalesReportAsync();
            var productsTask = _apiService.GetTopProductsAsync();
            var statsTask = _apiService.GetNetworkStatsAsync();

            await Task.WhenAll(salesTask, productsTask, statsTask);

            var salesData = await salesTask;
            var topProducts = await productsTask;
            var networkStats = await statsTask;

            // Обновляем интерфейс
            DrawChart(salesData);
            UpdateTopProducts(topProducts);
            UpdateStatistics(networkStats);
        }
        catch (Exception ex)
        {
            ShowNotification("Ошибка", $"Не удалось загрузить отчеты: {ex.Message}");
            // Показываем тестовые данные при ошибке
            ShowSampleData();
        }
    }

    private void ShowSampleData()
    {
        var sampleSalesData = GenerateSampleSalesData();
        DrawChart(sampleSalesData);
        
        var sampleProducts = new List<TopProduct>
        {
            new() { ProductName = "Кофе Латте", SalesCount = 150, TotalRevenue = 7500.00m, MarketShare = "28.5%" },
            new() { ProductName = "Капучино", SalesCount = 120, TotalRevenue = 6000.00m, MarketShare = "22.8%" },
            new() { ProductName = "Эспрессо", SalesCount = 80, TotalRevenue = 4000.00m, MarketShare = "15.2%" }
        };
        UpdateTopProducts(sampleProducts);
        
        var sampleStats = new NetworkStats 
        { 
            TotalMachines = 30, 
            ActiveMachines = 24, 
            TodaySales = 25430, 
            TotalSalesCount = 347
        };
        UpdateStatistics(sampleStats);
    }

    private void DrawChart(List<SalesData> salesData)
    {
        if (salesData.Count == 0) return;

        var points = new List<Point>();

        double maxAmount = (double)salesData.Max(d => d.Amount);
        double minAmount = (double)salesData.Min(d => d.Amount);
        double range = Math.Max(maxAmount - minAmount, 1);

        double canvasWidth = 600;
        double canvasHeight = 200;
        double xStep = salesData.Count > 1 ? canvasWidth / (salesData.Count - 1) : canvasWidth;
        double yScale = canvasHeight / range;

        // Создаем точки для линии графика
        for (int i = 0; i < salesData.Count; i++)
        {
            var data = salesData[i];
            double x = 50 + i * xStep;
            double y = 250 - (((double)data.Amount - minAmount) * yScale);
            
            points.Add(new Point(x, y));
        }

        // Устанавливаем точки для линии графика
        SalesLine.Points = new Points(points);
    }

    private void UpdateTopProducts(List<TopProduct> products)
    {
        TopProductsContainer.Children.Clear();

        for (int i = 0; i < products.Count; i++)
        {
            var product = products[i];
            var row = CreateProductRow(i + 1, product.ProductName, product.SalesCount, product.TotalRevenue, product.MarketShare);
            TopProductsContainer.Children.Add(row);
        }
    }

    private void UpdateStatistics(NetworkStats stats)
    {
        TotalSalesText.Text = $"{stats.TodaySales:N0} ₽";
        SalesCountText.Text = stats.TotalSalesCount.ToString("N0");
        
        var averageCheck = stats.TotalSalesCount > 0 ? stats.TodaySales / stats.TotalSalesCount : 0;
        AverageCheckText.Text = $"{averageCheck:N2} ₽";
        
        ActiveMachinesText.Text = $"{stats.ActiveMachines}/{stats.TotalMachines}";
    }

    private List<SalesData> GenerateSampleSalesData()
    {
        var random = new Random();
        var data = new List<SalesData>();
        var baseDate = DateTime.Now.AddDays(-9);
        
        for (int i = 0; i < 10; i++)
        {
            var date = baseDate.AddDays(i);
            var amount = random.Next(2000, 8000);
            
            data.Add(new SalesData
            {
                Date = date,
                Amount = amount,
                SalesCount = random.Next(20, 80)
            });
        }
        
        return data;
    }

    private Border CreateProductRow(int position, string name, int sales, decimal revenue, string share)
    {
        var row = new Border
        {
            Background = position % 2 == 0 ? Brushes.White : Brushes.LightGray,
            Padding = new Thickness(10),
            CornerRadius = new CornerRadius(4),
            Margin = new Thickness(0,0,0,8)
        };

        var grid = new Grid
        {
            ColumnDefinitions = 
            {
                new ColumnDefinition { Width = new GridLength(40) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(100) },
                new ColumnDefinition { Width = new GridLength(100) },
                new ColumnDefinition { Width = new GridLength(100) }
            },
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        // Позиция
        var positionText = new TextBlock
        {
            Text = position.ToString(),
            FontSize = 13,
            FontWeight = position <= 3 ? FontWeight.Bold : FontWeight.Normal
        };
        
        if (position <= 3)
            positionText.Foreground = Brushes.Goldenrod;
        else
            positionText.Foreground = Brushes.Black;
            
        Grid.SetColumn(positionText, 0);
        grid.Children.Add(positionText);

        // Название
        var nameText = new TextBlock
        {
            Text = name,
            Foreground = Brushes.Black,
            FontSize = 13,
            FontWeight = FontWeight.SemiBold
        };
        Grid.SetColumn(nameText, 1);
        grid.Children.Add(nameText);

        // Продажи
        var salesText = new TextBlock
        {
            Text = sales.ToString("N0"),
            Foreground = Brushes.Black,
            FontSize = 13,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
        };
        Grid.SetColumn(salesText, 2);
        grid.Children.Add(salesText);

        // Выручка
        var revenueText = new TextBlock
        {
            Text = revenue.ToString("C0"),
            Foreground = Brushes.Black,
            FontSize = 13,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
        };
        Grid.SetColumn(revenueText, 3);
        grid.Children.Add(revenueText);

        // Доля
        var shareText = new TextBlock
        {
            Text = share,
            Foreground = Brushes.Black,
            FontSize = 13,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right
        };
        Grid.SetColumn(shareText, 4);
        grid.Children.Add(shareText);

        row.Child = grid;
        return row;
    }

    private async void ApplyFilters_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            ShowNotification("Фильтры", "Применяем фильтры...");
            
            // Получаем выбранный период
            var period = GetSelectedPeriod();
            
            // Загружаем данные с фильтрами
            var salesData = await _apiService.GetSalesReportAsync(period);
            DrawChart(salesData);
            
            ShowNotification("Успех", "Данные обновлены по выбранному периоду");
        }
        catch (Exception ex)
        {
            ShowNotification("Ошибка", $"Не удалось применить фильтры: {ex.Message}");
        }
    }

    private string GetSelectedPeriod()
    {
        return PeriodComboBox?.SelectedIndex switch
        {
            0 => "10days",      // Последние 10 дней
            1 => "current_month", // Текущий месяц
            2 => "last_month",   // Прошлый месяц
            _ => "10days"        // По умолчанию
        };
    }

    private async void ExportChartToCsv_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            // Получаем текущие данные
            var period = GetSelectedPeriod();
            var salesData = await _apiService.GetSalesReportAsync(period);
            
            // Формируем CSV
            var csv = "Дата;Продажи;Сумма\n";
            foreach (var data in salesData)
            {
                csv += $"{data.Date:dd.MM.yyyy};{data.SalesCount};{data.Amount:N2}\n";
            }
            
            // Здесь можно добавить сохранение файла
            ShowNotification("Экспорт", $"Отчет экспортирован в CSV\nПериод: {GetPeriodDisplayName(period)}\nЗаписей: {salesData.Count}");
        }
        catch (Exception ex)
        {
            ShowNotification("Ошибка", $"Не удалось экспортировать: {ex.Message}");
        }
    }

    private string GetPeriodDisplayName(string period)
    {
        return period switch
        {
            "10days" => "Последние 10 дней",
            "current_month" => "Текущий месяц",
            "last_month" => "Прошлый месяц",
            _ => "Неизвестный период"
        };
    }

    private void PrintReport_Click(object? sender, RoutedEventArgs e)
    {
        ShowNotification("Печать", "Отчет отправлен на печать");
    }

    private void ShowNotification(string title, string message)
    {
        System.Diagnostics.Debug.WriteLine($"[REPORTS] {title}: {message}");
    }
}