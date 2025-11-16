using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FranchaisorDesktop.Models;
using FranchaisorDesktop.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FranchaisorDesktop.ViewModels;

public partial class MachinesViewModel : ViewModelBase
{
    private readonly IApiService _apiService;
    
    [ObservableProperty]
    private List<VendingMachine> machines = new();
    
    [ObservableProperty]
    private VendingMachine? selectedMachine;

    public MachinesViewModel(IApiService apiService)
    {
        _apiService = apiService;
        LoadMachines();
    }

    [RelayCommand]
    private async void LoadMachines()
    {
        Machines = await _apiService.GetVendingMachinesAsync();
    }
}