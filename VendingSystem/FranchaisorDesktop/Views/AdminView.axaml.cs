using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FranchaisorDesktop.Services;
using FranchaisorDesktop.Models;

namespace FranchaisorDesktop.Views;

public partial class AdminView : UserControl
{
    private List<VendingMachine> _allMachines = new();
    private List<VendingMachine> _filteredMachines = new();
    private int _currentPage = 1;
    private int _pageSize = 10;
    private int _totalPages = 1;
    private ApiService _apiService = new ApiService();

    public AdminView()
    {
        InitializeComponent();
        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        try
        {
            ShowLoadingIndicator();
            _allMachines = await _apiService.GetVendingMachinesAsync();
            ApplyFilters();
            HideLoadingIndicator();
        }
        catch (Exception ex)
        {
            HideLoadingIndicator();
            ShowNotification("Ошибка", $"Не удалось загрузить данные: {ex.Message}");
        }
    }

    private void ShowLoadingIndicator()
    {
        System.Diagnostics.Debug.WriteLine("Загрузка данных...");
    }

    private void HideLoadingIndicator()
    {
        System.Diagnostics.Debug.WriteLine("Данные загружены");
    }

    private string GetRandomLocation(int index)
    {
        var locations = new[]
        {
            "ТЦ Мега, 1 этаж",
            "Бизнес-центр Север", 
            "Аэропорт, терминал А",
            "Университет, корпус А",
            "ТРЦ Глобус, 2 этаж",
            "Метро Пушкинская",
            "БЦ Омега Плаза",
            "ТЦ Авиапарк, 3 этаж"
        };
        return locations[index % locations.Length];
    }

    private void ApplyFilters()
    {
        var searchText = SearchTextBox?.Text?.ToLower() ?? "";
        _filteredMachines = _allMachines.Where(machine =>
            machine.Name.ToLower().Contains(searchText) ||
            machine.Location.ToLower().Contains(searchText) ||
            machine.Model.ToLower().Contains(searchText)).ToList();

        var franchiseeFilter = FranchiseeFilter?.SelectedIndex ?? 0;
        if (franchiseeFilter > 0)
        {
            var franchisee = (FranchiseeFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (!string.IsNullOrEmpty(franchisee))
            {
                _filteredMachines = _filteredMachines
                    .Where(m => m.Franchisee == franchisee)
                    .ToList();
            }
        }

        UpdatePagination();
        UpdateTable();
    }

    private void UpdatePagination()
    {
        _totalPages = (int)Math.Ceiling((double)_filteredMachines.Count / _pageSize);
        if (_currentPage > _totalPages) _currentPage = Math.Max(1, _totalPages);
        if (_totalPages == 0) _totalPages = 1;

        var startIndex = (_currentPage - 1) * _pageSize + 1;
        var endIndex = Math.Min(_currentPage * _pageSize, _filteredMachines.Count);
        
        if (PaginationInfoText != null)
        {
            PaginationInfoText.Text = _filteredMachines.Count > 0 
                ? $"{startIndex}-{endIndex} из {_filteredMachines.Count}" 
                : "0 из 0";
        }
        
        if (PageInfoText != null)
        {
            PageInfoText.Text = $"Страница {_currentPage} из {_totalPages}";
        }

        if (PrevPageButton != null)
            PrevPageButton.IsEnabled = _currentPage > 1;
        if (NextPageButton != null)
            NextPageButton.IsEnabled = _currentPage < _totalPages;
    }

    private void UpdateTable()
    {
        if (MachinesContainer == null) return;
        
        MachinesContainer.Children.Clear();

        if (_filteredMachines.Count == 0)
        {
            var noResults = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(40),
                Child = new TextBlock
                {
                    Text = "Аппараты не найдены",
                    Foreground = Brushes.Gray,
                    FontSize = 14,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                }
            };
            MachinesContainer.Children.Add(noResults);
            return;
        }

        var pageData = _filteredMachines
            .Skip((_currentPage - 1) * _pageSize)
            .Take(_pageSize)
            .ToList();

        for (int i = 0; i < pageData.Count; i++)
        {
            var machine = pageData[i];
            var row = CreateMachineRow(machine, i);
            MachinesContainer.Children.Add(row);
        }
    }

    private Border CreateMachineRow(VendingMachine machine, int index)
    {
        var background = index % 2 == 0 ? Brushes.White : Brushes.LightGray;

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
                new ColumnDefinition { Width = new GridLength(60) },
                new ColumnDefinition { Width = new GridLength(120) },
                new ColumnDefinition { Width = new GridLength(180) },
                new ColumnDefinition { Width = new GridLength(120) },
                new ColumnDefinition { Width = new GridLength(150) },
                new ColumnDefinition { Width = new GridLength(120) },
                new ColumnDefinition { Width = new GridLength(100) },
                new ColumnDefinition { Width = new GridLength(80) }
            },
            Margin = new Thickness(16),
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        // ID
        var idText = new TextBlock
        {
            Text = machine.Id.ToString(),
            Foreground = Brushes.Black,
            FontSize = 13
        };
        Grid.SetColumn(idText, 0);
        grid.Children.Add(idText);

        // Название
        var nameText = new TextBlock
        {
            Text = machine.Name,
            Foreground = Brushes.Black,
            FontSize = 13,
            FontWeight = FontWeight.SemiBold
        };
        Grid.SetColumn(nameText, 1);
        grid.Children.Add(nameText);

        // Местоположение
        var locationText = new TextBlock
        {
            Text = machine.Location,
            Foreground = Brushes.Black,
            FontSize = 13
        };
        Grid.SetColumn(locationText, 2);
        grid.Children.Add(locationText);

        // Модель
        var modelText = new TextBlock
        {
            Text = machine.Model,
            Foreground = Brushes.Black,
            FontSize = 13
        };
        Grid.SetColumn(modelText, 3);
        grid.Children.Add(modelText);

        // Франчайзи
        var franchiseeText = new TextBlock
        {
            Text = machine.Franchisee,
            Foreground = Brushes.Black,
            FontSize = 13
        };
        Grid.SetColumn(franchiseeText, 4);
        grid.Children.Add(franchiseeText);

        // Модем
        var modemColor = machine.Modem == "-1" ? Brushes.Red : Brushes.Green;
        var modemText = new TextBlock
        {
            Text = machine.Modem,
            Foreground = modemColor,
            FontSize = 13,
            FontWeight = FontWeight.SemiBold
        };
        Grid.SetColumn(modemText, 5);
        grid.Children.Add(modemText);

        // Статус
        var statusColor = machine.Status switch
        {
            "Активен" => Brushes.Green,
            "Обслуживание" => Brushes.Orange,
            "Неактивен" => Brushes.Red,
            _ => Brushes.Gray
        };

        var statusBorder = new Border
        {
            Background = statusColor,
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(6, 2),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left
        };

        var statusText = new TextBlock
        {
            Text = machine.Status,
            Foreground = Brushes.White,
            FontSize = 11,
            FontWeight = FontWeight.SemiBold
        };
        statusBorder.Child = statusText;
        Grid.SetColumn(statusBorder, 6);
        grid.Children.Add(statusBorder);

        // Кнопки действий
        var actionsPanel = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 4
        };

        var editButton = new Button
        {
            Content = "✏️",
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            FontSize = 12,
            Padding = new Thickness(4),
            Tag = machine.Id.ToString()
        };
        editButton.Click += EditMachine_Click;

        var deleteButton = new Button
        {
            Content = "🗑️",
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            FontSize = 12,
            Padding = new Thickness(4),
            Tag = machine.Id.ToString()
        };
        deleteButton.Click += DeleteMachine_Click;

        var unbindButton = new Button
        {
            Content = "📱",
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            FontSize = 12,
            Padding = new Thickness(4),
            Tag = machine.Id.ToString(),
            IsEnabled = machine.Modem != "-1"
        };
        if (machine.Modem == "-1")
        {
            unbindButton.Foreground = Brushes.Gray;
        }
        unbindButton.Click += UnbindModem_Click;

        actionsPanel.Children.Add(editButton);
        actionsPanel.Children.Add(deleteButton);
        actionsPanel.Children.Add(unbindButton);

        Grid.SetColumn(actionsPanel, 7);
        grid.Children.Add(actionsPanel);

        row.Child = grid;
        return row;
    }

    private void PrevPageButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            UpdatePagination();
            UpdateTable();
        }
    }

    private void NextPageButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_currentPage < _totalPages)
        {
            _currentPage++;
            UpdatePagination();
            UpdateTable();
        }
    }

    private void PageSizeComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _pageSize = PageSizeComboBox?.SelectedIndex switch
        {
            0 => 10,
            1 => 25,
            2 => 50,
            _ => 10
        };
        _currentPage = 1;
        ApplyFilters();
    }

    private void SearchTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _currentPage = 1;
        ApplyFilters();
    }

    private void FranchiseeFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _currentPage = 1;
        ApplyFilters();
    }

    private void EditMachine_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string machineId)
        {
            ShowNotification("Редактирование", $"Редактируется аппарат {machineId}");
        }
    }

    private void DeleteMachine_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string machineId)
        {
            ShowNotification("Удаление", $"Удаляется аппарат {machineId}");
        }
    }

    private void UnbindModem_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string machineId)
        {
            ShowNotification("Отвязка модема", $"Отвязывается модем аппарата {machineId}");
        }
    }

    private void ShowAddMachineForm(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "ДОБАВЛЕНИЕ АППАРАТА",
            Width = 700,
            Height = 800,
            Background = Brushes.White,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        
        dialog.Content = new AddMachineView();
        dialog.ShowDialog((Window)this.VisualRoot);
    }

    private void ExportToCsv(object? sender, RoutedEventArgs e)
    {
        ShowNotification("Экспорт запущен", "Данные экспортируются в CSV...");
    }

    private void ExportToPdf(object? sender, RoutedEventArgs e)
    {
        ShowNotification("Экспорт запущен", "Данные экспортируются в PDF...");
    }

    private void ExportToHtml(object? sender, RoutedEventArgs e)
    {
        ShowNotification("Экспорт запущен", "Данные экспортируются в HTML...");
    }

    private void ShowNotification(string title, string message)
    {
        System.Diagnostics.Debug.WriteLine($"[NOTIFICATION] {title}: {message}");
    }
}