using CommunityToolkit.Mvvm.ComponentModel;

namespace FranchaisorDesktop.Models;

public partial class VendingMachine : ObservableObject
{
    [ObservableProperty]
    private int id;
    
    [ObservableProperty]
    private string name = string.Empty;
    
    [ObservableProperty]
    private string location = string.Empty;
    
    [ObservableProperty]
    private string model = string.Empty;
    
    [ObservableProperty]
    private string status = "Работает";
    
    [ObservableProperty]
    private decimal totalRevenue;
    
    [ObservableProperty]
    private string company = string.Empty;

    // ДОБАВЬ ЭТИ СВОЙСТВА:
    [ObservableProperty]
    private string franchisee = string.Empty;
    
    [ObservableProperty]
    private string modem = string.Empty;
    
    [ObservableProperty]
    private string serialNumber = string.Empty;
}