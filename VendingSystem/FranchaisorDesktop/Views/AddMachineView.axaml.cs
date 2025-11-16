using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace FranchaisorDesktop.Views;

public partial class AddMachineView : UserControl
{
    public AddMachineView()
    {
        InitializeComponent();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        // Закрываем окно
        if (this.VisualRoot is Window window)
        {
            window.Close();
        }
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (ValidateForm())
        {
            SaveMachineData();
            ShowSuccessMessage();
            
            // Закрываем окно после успешного сохранения
            if (this.VisualRoot is Window window)
            {
                window.Close();
            }
        }
    }

    private bool ValidateForm()
    {
        HideError();

        // Проверка обязательных полей
        if (string.IsNullOrWhiteSpace(LocationInput.Text))
        {
            ShowError("Местоположение обязательно для заполнения");
            return false;
        }

        if (string.IsNullOrWhiteSpace(NameInput.Text))
        {
            ShowError("Название аппарата обязательно для заполнения");
            return false;
        }

        if (string.IsNullOrWhiteSpace(SerialNumberInput.Text))
        {
            ShowError("Серийный номер обязателен для заполнения");
            return false;
        }

        if (string.IsNullOrWhiteSpace(InventoryNumberInput.Text))
        {
            ShowError("Инвентарный номер обязателен для заполнения");
            return false;
        }

        // Проверка дат
        if (!ValidateDate(ManufactureDateInput.Text, "Дата изготовления"))
            return false;

        if (!ValidateDate(CommissioningDateInput.Text, "Дата ввода в эксплуатацию"))
            return false;

        // Проверка даты ввода в эксплуатацию (не может быть раньше даты изготовления)
        if (ValidateDate(ManufactureDateInput.Text, "") && ValidateDate(CommissioningDateInput.Text, ""))
        {
            var manufactureDate = ParseDate(ManufactureDateInput.Text);
            var commissioningDate = ParseDate(CommissioningDateInput.Text);
            
            if (commissioningDate < manufactureDate)
            {
                ShowError("Дата ввода в эксплуатацию не может быть раньше даты изготовления");
                return false;
            }
        }

        // Проверка ресурса ТА
        if (!int.TryParse(ResourceHoursInput.Text, out int resourceHours) || resourceHours <= 0)
        {
            ShowError("Ресурс ТА должен быть положительным числом");
            return false;
        }

        // Проверка времени обслуживания
        if (!string.IsNullOrWhiteSpace(ServiceTimeInput.Text))
        {
            if (!int.TryParse(ServiceTimeInput.Text, out int serviceTime) || serviceTime < 1 || serviceTime > 20)
            {
                ShowError("Время обслуживания должно быть от 1 до 20 часов");
                return false;
            }
        }

        // TODO: Проверка уникальности серийного и инвентарного номеров через API

        return true;
    }

    private bool ValidateDate(string dateText, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(dateText))
        {
            if (!string.IsNullOrEmpty(fieldName))
            {
                ShowError($"{fieldName} обязательна для заполнения");
            }
            return false;
        }

        if (!ParseDate(dateText, out DateTime date))
        {
            ShowError($"Неверный формат даты в поле {fieldName}. Используйте ДД.ММ.ГГГГ");
            return false;
        }

        // Проверка что дата не в будущем (для некоторых полей)
        if (date > DateTime.Now && (fieldName.Contains("изготовления") || fieldName.Contains("инвентаризации")))
        {
            ShowError($"{fieldName} не может быть в будущем");
            return false;
        }

        return true;
    }

    private DateTime ParseDate(string dateText)
    {
        if (DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            return result;
        return DateTime.MinValue;
    }

    private bool ParseDate(string dateText, out DateTime result)
    {
        return DateTime.TryParseExact(dateText, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
    }

    private void SaveMachineData()
    {
        // TODO: Реализовать сохранение через API
        var machineData = new
        {
            Location = LocationInput.Text,
            Name = NameInput.Text,
            Model = (ModelInput.SelectedItem as ComboBoxItem)?.Content?.ToString(),
            Type = (TypeInput.SelectedItem as ComboBoxItem)?.Content?.ToString(),
            SerialNumber = SerialNumberInput.Text,
            InventoryNumber = InventoryNumberInput.Text,
            Manufacturer = ManufacturerInput.Text,
            Country = (CountryInput.SelectedItem as ComboBoxItem)?.Content?.ToString(),
            ManufactureDate = ManufactureDateInput.Text,
            CommissioningDate = CommissioningDateInput.Text,
            LastVerificationDate = LastVerificationDateInput.Text,
            VerificationInterval = VerificationIntervalInput.Text,
            InventoryDate = InventoryDateInput.Text,
            ResourceHours = ResourceHoursInput.Text,
            ServiceTime = ServiceTimeInput.Text,
            NextRepairDate = NextRepairDateInput.Text,
            VerificationEmployee = VerificationEmployeeInput.Text,
            Status = (StatusInput.SelectedItem as ComboBoxItem)?.Content?.ToString()
        };

        Console.WriteLine("Сохранение данных аппарата:");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(machineData, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
    }

    private void ShowSuccessMessage()
    {
        // TODO: Показать успешное уведомление
        Console.WriteLine("Аппарат успешно добавлен!");
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.IsVisible = true;
    }

    private void HideError()
    {
        ErrorText.IsVisible = false;
    }
}