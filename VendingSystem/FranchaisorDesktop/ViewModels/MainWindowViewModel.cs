using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FranchaisorDesktop.Models;
using FranchaisorDesktop.Services;
using System.Threading.Tasks;

namespace FranchaisorDesktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IApiService _apiService;
    
    [ObservableProperty]
    private string title = "Franchaisor Desktop";
    
    [ObservableProperty]
    private User? currentUser;
    
    [ObservableProperty]
    private bool isSidebarOpen = true;
    
    [ObservableProperty]
    private ViewModelBase? currentPage;

    public MainWindowViewModel(IApiService apiService)
    {
        _apiService = apiService;
        CurrentPage = new DashboardViewModel(_apiService);
        LoadUserData();
    }

    private async void LoadUserData()
    {
        CurrentUser = await _apiService.GetCurrentUserAsync();
    }

    [RelayCommand]
    private void ToggleSidebar()
    {
        IsSidebarOpen = !IsSidebarOpen;
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        CurrentPage = new DashboardViewModel(_apiService);
    }

    [RelayCommand]
    private void NavigateToMachines()
    {
        CurrentPage = new MachinesViewModel(_apiService);
    }
}