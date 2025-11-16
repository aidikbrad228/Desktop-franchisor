using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FranchaisorDesktop.Models;
using FranchaisorDesktop.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FranchaisorDesktop.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly IApiService _apiService;
    
    [ObservableProperty]
    private int workingMachines;
    
    [ObservableProperty]
    private int brokenMachines;
    
    [ObservableProperty]
    private int maintenanceMachines;
    
    [ObservableProperty]
    private decimal totalRevenue;
    
    [ObservableProperty]
    private List<Sale> recentSales = new();

    public double EfficiencyPercent => TotalMachines > 0 ? (double)WorkingMachines / TotalMachines * 100 : 0;
    
    public int TotalMachines => WorkingMachines + BrokenMachines + MaintenanceMachines;

    public DashboardViewModel(IApiService apiService)
    {
        _apiService = apiService;
        LoadDashboardData();
    }

    [RelayCommand]
    private async void LoadDashboardData()
    {
        var machines = await _apiService.GetVendingMachinesAsync();
        WorkingMachines = machines.Count(m => m.Status == "Работает");
        BrokenMachines = machines.Count(m => m.Status == "Вышел из строя");
        MaintenanceMachines = machines.Count(m => m.Status == "На обслуживании");
        TotalRevenue = machines.Sum(m => m.TotalRevenue);
        
        var sales = await _apiService.GetSalesAsync(System.DateTime.Now.AddDays(-30), System.DateTime.Now);
        RecentSales = sales.Take(5).ToList();
    }
}