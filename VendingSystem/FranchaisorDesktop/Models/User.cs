using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FranchaisorDesktop.Models;

public partial class User : ObservableObject
{
    [ObservableProperty]
    private int id;
    
    [ObservableProperty]
    private string fullName = string.Empty;
    
    [ObservableProperty]
    private string email = string.Empty;
    
    [ObservableProperty]
    private string role = string.Empty;

    public string Initials => GetInitials();

    private string GetInitials()
    {
        if (string.IsNullOrEmpty(FullName)) return "U";
        var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2) return $"{parts[0][0]}{parts[1][0]}".ToUpper();
        return FullName.Length >= 2 ? FullName[..2].ToUpper() : "U";
    }
}