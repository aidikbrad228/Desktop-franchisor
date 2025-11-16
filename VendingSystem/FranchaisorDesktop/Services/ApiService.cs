using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using FranchaisorDesktop.Models;

namespace FranchaisorDesktop.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "http://localhost:5183";

    public ApiService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        await Task.Delay(1000);
        return true;
    }

    public async Task<User> GetCurrentUserAsync()
    {
        await Task.Delay(500);
        return new User
        {
            Id = 1,
            FullName = "Иванов Алексей",
            Email = "test@mail.ru",
            Role = "Франчайзер"
        };
    }

    public async Task<List<VendingMachine>> GetVendingMachinesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/machines");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var apiMachines = JsonSerializer.Deserialize<List<ApiMachine>>(json);
                
                var machines = new List<VendingMachine>();
                foreach (var apiMachine in apiMachines ?? new List<ApiMachine>())
                {
                    machines.Add(new VendingMachine
                    {
                        Id = apiMachine.Id,
                        Name = $"TA-{apiMachine.Id:D3}",
                        Location = "ТЦ Мега",
                        Model = apiMachine.Model,
                        Status = apiMachine.Status,
                        Franchisee = "ООО ВендоСервис",
                        Modem = "Huawei E3372",
                        SerialNumber = apiMachine.SerialNumber
                    });
                }
                return machines;
            }
            return new List<VendingMachine>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка API: {ex.Message}");
            return new List<VendingMachine>
            {
                new() { Id = 1, Name = "TA-001", Location = "ТЦ Мега", Status = "Работает", Model = "Vendo 450" },
                new() { Id = 2, Name = "TA-002", Location = "Офис", Status = "На обслуживании", Model = "Samsung VM" }
            };
        }
    }

    public async Task<List<Sale>> GetSalesAsync(DateTime startDate, DateTime endDate)
    {
        await Task.Delay(200);
        return new List<Sale>
        {
            new() { Id = 1, ProductName = "Кофе", Amount = 150, SaleDate = DateTime.Now },
            new() { Id = 2, ProductName = "Чай", Amount = 100, SaleDate = DateTime.Now }
        };
    }

    // НОВЫЕ МЕТОДЫ ДЛЯ ОТЧЕТОВ
    public async Task<List<SalesData>> GetSalesReportAsync(string period = "10days")
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/reports/sales?period={period}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var apiData = JsonSerializer.Deserialize<List<ApiSalesReport>>(json);
                
                return apiData?.Select(d => new SalesData
                {
                    Date = d.Date,
                    Amount = d.TotalAmount,
                    SalesCount = d.SalesCount
                }).ToList() ?? new List<SalesData>();
            }
            return GenerateSampleSalesData();
        }
        catch
        {
            return GenerateSampleSalesData();
        }
    }

    public async Task<List<TopProduct>> GetTopProductsAsync(int limit = 5)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/reports/topproducts?limit={limit}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<TopProduct>>(json) ?? new List<TopProduct>();
            }
            return GetSampleTopProducts();
        }
        catch
        {
            return GetSampleTopProducts();
        }
    }

    public async Task<NetworkStats> GetNetworkStatsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/reports/networkstats");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<NetworkStats>(json) ?? new NetworkStats();
            }
            return GetSampleNetworkStats();
        }
        catch
        {
            return GetSampleNetworkStats();
        }
    }

    // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
    private List<SalesData> GenerateSampleSalesData()
    {
        var random = new Random();
        var data = new List<SalesData>();
        var baseDate = DateTime.Now.AddDays(-9);
        
        for (int i = 0; i < 10; i++)
        {
            var date = baseDate.AddDays(i);
            var amount = random.Next(2000, 8000);
            
            data.Add(new SalesData
            {
                Date = date,
                Amount = amount,
                SalesCount = random.Next(20, 80)
            });
        }
        
        return data;
    }

    private List<TopProduct> GetSampleTopProducts()
    {
        return new List<TopProduct>
        {
            new() { ProductName = "Кофе Латте", SalesCount = 150, TotalRevenue = 7500.00m, MarketShare = "28.5%" },
            new() { ProductName = "Капучино", SalesCount = 120, TotalRevenue = 6000.00m, MarketShare = "22.8%" },
            new() { ProductName = "Эспрессо", SalesCount = 80, TotalRevenue = 4000.00m, MarketShare = "15.2%" }
        };
    }

    private NetworkStats GetSampleNetworkStats()
    {
        return new NetworkStats 
        { 
            TotalMachines = 30, 
            ActiveMachines = 24, 
            TodaySales = 25430, 
            MonthSales = 347000,
            TotalSalesCount = 347,
            Efficiency = 80.0
        };
    }

    // МОДЕЛИ ДЛЯ API ОТВЕТОВ
    private class ApiMachine
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    private class ApiSalesReport
    {
        public DateTime Date { get; set; }
        public int SalesCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}

// МОДЕЛИ ДАННЫХ ДЛЯ ОТЧЕТОВ
public class SalesData
{
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public int SalesCount { get; set; }
}

public class TopProduct
{
    public string ProductName { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public string MarketShare { get; set; } = string.Empty;
}

public class NetworkStats
{
    public long TotalMachines { get; set; }
    public long ActiveMachines { get; set; }
    public decimal TodaySales { get; set; }
    public decimal MonthSales { get; set; }
    public long TotalSalesCount { get; set; }
    public double Efficiency { get; set; }
}