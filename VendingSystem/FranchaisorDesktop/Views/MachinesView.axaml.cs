using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Layout;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FranchaisorDesktop.Views;

public partial class MachinesView : UserControl
{
    private List<MachineData> _allMachines = new();
    private List<MachineData> _filteredMachines = new();

    public MachinesView()
    {
        InitializeComponent();
        LoadSampleData();
        ApplyFilter();
    }

    private void LoadSampleData()
    {
        _allMachines = new List<MachineData>
        {
            new() { Id = "001", Name = "TA-001", Location = "ТЦ Мега, 1 этаж", Model = "Vendo 450", 
                   Status = "Работает", Income = "125000", Connection = "Online", ConnectionType = "4G" },
            new() { Id = "002", Name = "TA-002", Location = "Бизнес-центр Север", Model = "Samsung VM", 
                   Status = "Обслуживание", Income = "89000", Connection = "Online", ConnectionType = "Wi-Fi" },
            new() { Id = "003", Name = "TA-003", Location = "Аэропорт, зона вылета", Model = "Crane 580", 
                   Status = "Не работает", Income = "67500", Connection = "Offline", ConnectionType = "Ethernet" },
            new() { Id = "004", Name = "TA-004", Location = "Университет, корпус А", Model = "Vendo 450", 
                   Status = "Работает", Income = "95000", Connection = "Online", ConnectionType = "4G" },
            new() { Id = "005", Name = "TA-005", Location = "ТРЦ Глобус, 2 этаж", Model = "Royal 300", 
                   Status = "Работает", Income = "112000", Connection = "Online", ConnectionType = "Wi-Fi" }
        };
    }

    private void ApplyFilter_Click(object? sender, RoutedEventArgs e)
    {
        ApplyFilter();
    }

    private void ResetFilter_Click(object? sender, RoutedEventArgs e)
    {
        StatusFilter.SelectedIndex = 0;
        ConnectionFilter.SelectedIndex = 0;
        AdditionalStatusFilter.SelectedIndex = 0;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        // Применяем фильтры
        _filteredMachines = _allMachines.Where(machine =>
        {
            // Фильтр по статусу
            var statusFilter = StatusFilter.SelectedIndex;
            if (statusFilter > 0)
            {
                var status = statusFilter switch
                {
                    1 => "Работает",
                    2 => "Не работает", 
                    3 => "Обслуживание",
                    _ => ""
                };
                if (machine.Status != status) return false;
            }

            // Фильтр по типу подключения
            var connectionFilter = ConnectionFilter.SelectedIndex;
            if (connectionFilter > 0)
            {
                var connectionType = connectionFilter switch
                {
                    1 => "4G",
                    2 => "Ethernet",
                    3 => "Wi-Fi",
                    _ => ""
                };
                if (machine.ConnectionType != connectionType) return false;
            }

            return true;
        }).ToList();

        UpdateStatistics();
        UpdateMachinesTable();
    }

    private void UpdateStatistics()
    {
        var total = _filteredMachines.Count;
        var working = _filteredMachines.Count(m => m.Status == "Работает");
        var broken = _filteredMachines.Count(m => m.Status == "Не работает");
        var maintenance = _filteredMachines.Count(m => m.Status == "Обслуживание");

        // Обновляем статистику
        TotalMachinesText.Text = $"Итого автоматов: {total}";
        TotalCountText.Text = total.ToString();
        WorkingCountText.Text = working.ToString();
        BrokenCountText.Text = (broken + maintenance).ToString();

        // Обновляем общую сумму денег
        var totalMoney = _filteredMachines.Sum(m => decimal.Parse(m.Income));
        TotalMoneyText.Text = $"Денег в аппаратах: {totalMoney:N0} ₽";
        MoneyCountText.Text = $"{totalMoney:N0} ₽";
    }

    private void UpdateMachinesTable()
    {
        MachinesContainer.Children.Clear();

        foreach (var machine in _filteredMachines)
        {
            var row = CreateMachineRow(machine);
            MachinesContainer.Children.Add(row);
        }

        // Если нет результатов
        if (_filteredMachines.Count == 0)
        {
            var noResults = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(40),
                Child = new TextBlock
                {
                    Text = "По выбранным фильтрам аппараты не найдены",
                    Foreground = Brushes.Gray,
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            MachinesContainer.Children.Add(noResults);
        }
    }
private Border CreateMachineRow(MachineData machine)
{
    // Используем одинаковый тип Brush
    var background = MachinesContainer.Children.Count % 2 == 0 ? 
        Brushes.White : 
        Brushes.LightGray; // Заменяем на стандартный Brush

    var row = new Border
    {
        Background = background,
        BorderBrush = Brushes.LightGray,
        BorderThickness = new Thickness(0, 0, 0, 1)
    };

    var grid = new Grid
    {
        ColumnDefinitions = 
        {
            new ColumnDefinition { Width = new GridLength(80) },
            new ColumnDefinition { Width = new GridLength(150) },
            new ColumnDefinition { Width = new GridLength(200) },
            new ColumnDefinition { Width = new GridLength(120) },
            new ColumnDefinition { Width = new GridLength(100) },
            new ColumnDefinition { Width = new GridLength(120) },
            new ColumnDefinition { Width = new GridLength(100) },
            new ColumnDefinition { Width = new GridLength(60) }
        },
        Margin = new Thickness(18),
        VerticalAlignment = VerticalAlignment.Center
    };

    // ID
    var idText = new TextBlock
    {
        Text = machine.Id,
        Foreground = Brushes.Black
    };
    Grid.SetColumn(idText, 0);
    grid.Children.Add(idText);

    // Название
    var nameText = new TextBlock
    {
        Text = machine.Name,
        Foreground = Brushes.Black,
        FontWeight = FontWeight.SemiBold
    };
    Grid.SetColumn(nameText, 1);
    grid.Children.Add(nameText);

    // Местоположение
    var locationText = new TextBlock
    {
        Text = machine.Location,
        Foreground = Brushes.Black
    };
    Grid.SetColumn(locationText, 2);
    grid.Children.Add(locationText);

    // Модель
    var modelText = new TextBlock
    {
        Text = machine.Model,
        Foreground = Brushes.Black
    };
    Grid.SetColumn(modelText, 3);
    grid.Children.Add(modelText);

    // Статус
    var statusColor = machine.Status switch
    {
        "Работает" => Brushes.Green,
        "Не работает" => Brushes.Red,
        "Обслуживание" => Brushes.Orange,
        _ => Brushes.Gray
    };

    var statusBorder = new Border
    {
        Background = statusColor,
        CornerRadius = new CornerRadius(6),
        Padding = new Thickness(8, 4),
        HorizontalAlignment = HorizontalAlignment.Left
    };

    var statusText = new TextBlock
    {
        Text = machine.Status,
        Foreground = Brushes.White,
        FontSize = 11,
        FontWeight = FontWeight.SemiBold
    };
    statusBorder.Child = statusText;
    Grid.SetColumn(statusBorder, 4);
    grid.Children.Add(statusBorder);

    // Доход
    var incomeColor = machine.Status == "Работает" ? Brushes.Green : Brushes.Black;
    var incomeText = new TextBlock
    {
        Text = $"{int.Parse(machine.Income):N0} ₽",
        Foreground = incomeColor,
        FontWeight = FontWeight.SemiBold
    };
    Grid.SetColumn(incomeText, 5);
    grid.Children.Add(incomeText);

    // Связь
    var connectionColor = machine.Connection == "Online" ? Brushes.Green : Brushes.Red;
    var connectionText = new TextBlock
    {
        Text = machine.Connection,
        Foreground = connectionColor,
        FontWeight = FontWeight.SemiBold
    };
    Grid.SetColumn(connectionText, 6);
    grid.Children.Add(connectionText);

    // Кнопка действий
    var actionButton = new Button
    {
        Content = "⋯",
        Background = Brushes.Transparent,
        Foreground = Brushes.Gray,
        Padding = new Thickness(8, 4),
        CornerRadius = new CornerRadius(4),
        FontSize = 16
    };
    Grid.SetColumn(actionButton, 7);
    grid.Children.Add(actionButton);

    row.Child = grid;
    return row;
}
}

public class MachineData
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Income { get; set; } = string.Empty;
    public string Connection { get; set; } = string.Empty;
    public string ConnectionType { get; set; } = string.Empty;
}