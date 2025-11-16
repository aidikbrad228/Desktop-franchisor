using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System;

namespace FranchaisorDesktop.Views;

public partial class MainWindow : Window
{
    private Button? _activeButton;

    public MainWindow()
    {
        InitializeComponent();
        SetActiveButton("Главная");
    }

    private void SetActiveButton(string buttonName)
    {
        var buttons = new[] { "Главная", "Монитор ТА", "Отчеты", "Учет ТМЦ", "Администрирование" };
        
        foreach (var name in buttons)
        {
            var button = this.FindControl<Button>($"Btn{name.Replace(" ", "").Replace("А", "A")}");
            if (button != null)
            {
                button.Background = name == buttonName ? 
                    new SolidColorBrush(Color.Parse("#00d4ff30")) : 
                    Brushes.Transparent;
                
                button.Foreground = name == buttonName ? 
                    new SolidColorBrush(Color.Parse("#00d4ff")) : 
                    new SolidColorBrush(Color.Parse("#a0a0c0"));
                
                var border = button.Parent as Border;
                if (border != null)
                {
                    border.BorderBrush = name == buttonName ? 
                        new SolidColorBrush(Color.Parse("#00d4ff")) : 
                        Brushes.Transparent;
                    
                    border.Background = name == buttonName ? 
                        new SolidColorBrush(Color.Parse("#00d4ff20")) : 
                        Brushes.Transparent;
                }
            }
        }
        _activeButton = this.FindControl<Button>($"Btn{buttonName.Replace(" ", "").Replace("А", "A")}");
    }

    private void UserMenuButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button button) return;

        // Создаем контейнер с стилизацией
        var menuContainer = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#1a1a2a")),
            BorderBrush = new SolidColorBrush(Color.Parse("#00d4ff")),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(10),
            Child = CreateUserMenuContent()
        };

        // Используем Flyout
        var flyout = new Flyout
        {
            Content = menuContainer,
            Placement = PlacementMode.Bottom,
            ShowMode = FlyoutShowMode.Standard
        };

        flyout.ShowAt(button);
    }

    private StackPanel CreateUserMenuContent()
    {
        var stackPanel = new StackPanel
        {
            Spacing = 5,
            MinWidth = 180
        };

        // Кнопка профиля
        var profileButton = new Button
        {
            Content = CreateMenuItemContent("👤", "Мой профиль", "#e0e0e0"),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(8, 6)
        };
        profileButton.Click += (s, e) => ShowProfile();

        // Кнопка настроек
        var settingsButton = new Button
        {
            Content = CreateMenuItemContent("⚙️", "Настройки", "#e0e0e0"),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(8, 6)
        };
        settingsButton.Click += (s, e) => ShowSettings();

        // Разделитель
        var separator = new Border
        {
            Height = 1,
            Background = new SolidColorBrush(Color.Parse("#2a2a3a")),
            Margin = new Thickness(0, 5, 0, 5)
        };

        // Кнопка выхода
        var logoutButton = new Button
        {
            Content = CreateMenuItemContent("🚪", "Выйти из системы", "#ff4444"),
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Padding = new Thickness(8, 6)
        };
        logoutButton.Click += (s, e) => Logout();

        // Добавляем hover эффекты
        AddHoverEffect(profileButton);
        AddHoverEffect(settingsButton);
        AddHoverEffect(logoutButton);

        stackPanel.Children.Add(profileButton);
        stackPanel.Children.Add(settingsButton);
        stackPanel.Children.Add(separator);
        stackPanel.Children.Add(logoutButton);

        return stackPanel;
    }

    private StackPanel CreateMenuItemContent(string icon, string text, string color)
    {
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children =
            {
                new TextBlock 
                { 
                    Text = icon, 
                    FontSize = 14,
                    VerticalAlignment = VerticalAlignment.Center
                },
                new TextBlock 
                { 
                    Text = text, 
                    Foreground = new SolidColorBrush(Color.Parse(color)),
                    FontSize = 13,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        };
    }

    private void AddHoverEffect(Button button)
    {
        button.PointerEntered += (s, e) => 
        {
            button.Background = new SolidColorBrush(Color.Parse("#00d4ff20"));
        };
        
        button.PointerExited += (s, e) => 
        {
            button.Background = Brushes.Transparent;
        };
    }

    private void ShowProfile()
    {
        Console.WriteLine("Открытие профиля пользователя");
        ShowNotification("Профиль", "Функция профиля будет реализована позже");
    }

    private void ShowSettings()
    {
        Console.WriteLine("Открытие настроек");
        ShowNotification("Настройки", "Функция настроек будет реализована позже");
    }

    private void Logout()
    {
        Console.WriteLine("Выход из системы");
        ShowNotification("Выход", "Функция выхода будет реализована позже");
    }

    private void ShowNotification(string title, string message)
    {
        Console.WriteLine($"[{title}] {message}");
    }

    private void ShowDashboard(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SetActiveButton("Главная");
        if (ContentArea != null)
            ContentArea.Content = new DashboardView();
    }

    private void ShowMachines(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SetActiveButton("Монитор ТА");
        if (ContentArea != null)
            ContentArea.Content = new MachinesView();
    }

    private void ShowReports(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SetActiveButton("Отчеты");
        if (ContentArea != null)
            ContentArea.Content = CreatePlaceholder("📈 ОТЧЕТЫ", "Аналитика и детальные отчеты по продажам\n\n⚡ В разработке");
    }

    private void ShowInventory(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SetActiveButton("Учет ТМЦ");
        if (ContentArea != null)
            ContentArea.Content = CreatePlaceholder("📦 УЧЕТ ТМЦ", "Управление товарно-материальными ценностями\n\n⚡ В разработке");
    }

    private void ShowAdmin(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SetActiveButton("Администрирование");
        if (ContentArea != null)
            ContentArea.Content = new AdminView();
    }

    private Control CreatePlaceholder(string title, string description)
    {
        return new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 20,
            Children =
            {
                new Border
                {
                    Width = 80,
                    Height = 80,
                    CornerRadius = new CornerRadius(40),
                    Background = new SolidColorBrush(Color.Parse("#00d4ff20")),
                    BorderBrush = new SolidColorBrush(Color.Parse("#00d4ff")),
                    BorderThickness = new Thickness(2),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Child = new TextBlock
                    {
                        Text = "⚡",
                        FontSize = 32,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                },
                new TextBlock 
                { 
                    Text = title, 
                    FontSize = 28, 
                    Foreground = new SolidColorBrush(Color.Parse("#00d4ff")),
                    HorizontalAlignment = HorizontalAlignment.Center
                },
                new TextBlock 
                { 
                    Text = description, 
                    FontSize = 16,
                    Foreground = new SolidColorBrush(Color.Parse("#a0a0c0")),
                    TextAlignment = TextAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                }
            }
        };
    }
}