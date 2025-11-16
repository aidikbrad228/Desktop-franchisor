using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FranchaisorDesktop.Models;

namespace FranchaisorDesktop.Services;

public interface IApiService
{
    Task<bool> LoginAsync(string username, string password);
    Task<User> GetCurrentUserAsync();
    Task<List<VendingMachine>> GetVendingMachinesAsync();
    Task<List<Sale>> GetSalesAsync(DateTime startDate, DateTime endDate);
}