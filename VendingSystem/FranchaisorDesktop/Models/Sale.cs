using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FranchaisorDesktop.Models;

public partial class Sale : ObservableObject
{
    [ObservableProperty]
    private int id;
    
    [ObservableProperty]
    private int machineId;
    
    [ObservableProperty]
    private string productName = string.Empty;
    
    [ObservableProperty]
    private int quantity;
    
    [ObservableProperty]
    private decimal amount;
    
    [ObservableProperty]
    private DateTime saleDate;
}