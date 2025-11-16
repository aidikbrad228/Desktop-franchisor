using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// ДОБАВЬ ЭТУ СТРОКУ ↓
builder.WebHost.UseUrls("http://localhost:5183");

builder.Services.AddCors(options => options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));
var app = builder.Build();
app.UseCors("AllowAll");

var connectionString = "Host=localhost;Database=vending_machines;Username=postgres;Password=postgres";

// 📌 ВСЕ МЕТОДЫ ДОЛЖНЫ БЫТЬ ЗДЕСЬ (ПЕРЕД ENDPOINTS)

async Task<IResult> GetMachines()
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        using var cmd = new NpgsqlCommand("SELECT machine_id, serial_number, model, status FROM vending_machines ORDER BY machine_id", connection);
        using var reader = await cmd.ExecuteReaderAsync();
        
        var machines = new List<object>();
        while (await reader.ReadAsync())
        {
            machines.Add(new
            {
                Id = reader.GetInt32(0),
                SerialNumber = reader.GetString(1),
                Model = reader.GetString(2),
                Status = reader.GetString(3)
            });
        }
        return Results.Ok(machines);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

async Task<IResult> GetMachineById(int id)
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        using var cmd = new NpgsqlCommand("SELECT machine_id, serial_number, model, status FROM vending_machines WHERE machine_id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return Results.Ok(new
            {
                Id = reader.GetInt32(0),
                SerialNumber = reader.GetString(1),
                Model = reader.GetString(2),
                Status = reader.GetString(3)
            });
        }
        return Results.NotFound();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

async Task<IResult> GetSales()
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        // Пока вернем тестовые данные
        var sales = new[]
        {
            new { Id = 1, MachineId = 1, Amount = 50.00m, Date = DateTime.Now.AddDays(-1) },
            new { Id = 2, MachineId = 2, Amount = 100.00m, Date = DateTime.Now.AddDays(-2) }
        };
        
        return Results.Ok(sales);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

async Task<IResult> GetMachineSales(int machineId)
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        // Пока вернем тестовые данные
        var sales = new[]
        {
            new { Id = 1, MachineId = machineId, Amount = 50.00m, Date = DateTime.Now.AddDays(-1) },
            new { Id = 2, MachineId = machineId, Amount = 75.00m, Date = DateTime.Now.AddDays(-2) }
        };
        
        return Results.Ok(sales);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

async Task<IResult> GetMaintenanceRecords()
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        // Пока вернем тестовые данные
        var maintenance = new[]
        {
            new { 
                Id = 1, 
                MachineId = 1, 
                Type = "Плановое ТО", 
                Date = DateTime.Now.AddDays(-5),
                Technician = "Иванов И.И.",
                Description = "Замена фильтров, чистка аппарата"
            },
            new { 
                Id = 2, 
                MachineId = 2, 
                Type = "Ремонт", 
                Date = DateTime.Now.AddDays(-2),
                Technician = "Петров П.П.", 
                Description = "Замена купюроприемника"
            }
        };
        
        return Results.Ok(maintenance);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

// 📊 ЭНДПОИНТЫ ДЛЯ ОТЧЕТОВ
async Task<IResult> GetSalesReport(string? period)
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        string sql = @"SELECT 
                DATE(sale_date) as date,
                COUNT(*) as sales_count,
                SUM(amount) as total_amount
            FROM sales 
            WHERE 1=1";
        
        // Фильтр по периоду
        period ??= "10days";
        if (period == "10days")
            sql += " AND sale_date >= CURRENT_DATE - INTERVAL '10 days'";
        else if (period == "current_month")
            sql += " AND EXTRACT(MONTH FROM sale_date) = EXTRACT(MONTH FROM CURRENT_DATE)";
        else if (period == "last_month")
            sql += " AND EXTRACT(MONTH FROM sale_date) = EXTRACT(MONTH FROM CURRENT_DATE - INTERVAL '1 month')";
        
        sql += " GROUP BY DATE(sale_date) ORDER BY date";
        
        using var cmd = new NpgsqlCommand(sql, connection);
        using var reader = await cmd.ExecuteReaderAsync();
        
        var report = new List<object>();
        while (await reader.ReadAsync())
        {
            report.Add(new
            {
                Date = reader.GetDateTime(0),
                SalesCount = reader.GetInt32(1),
                TotalAmount = reader.GetDecimal(2)
            });
        }
        
        // Если нет данных, вернем тестовые
        if (report.Count == 0)
        {
            var random = new Random();
            var baseDate = DateTime.Now.AddDays(-9);
            for (int i = 0; i < 10; i++)
            {
                report.Add(new
                {
                    Date = baseDate.AddDays(i),
                    SalesCount = random.Next(20, 80),
                    TotalAmount = random.Next(2000, 8000)
                });
            }
        }
        
        return Results.Ok(report);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка базы: {ex.Message}");
    }
}

async Task<IResult> GetTopProducts(int? limit)
{
    try
    {
        limit ??= 5;
        
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        // Попробуем получить реальные данные
        try
        {
            var sql = @"
                SELECT 
                    product_name,
                    COUNT(*) as sales_count,
                    SUM(amount) as total_revenue
                FROM sales 
                WHERE product_name IS NOT NULL
                GROUP BY product_name
                ORDER BY total_revenue DESC
                LIMIT @limit";
            
            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@limit", limit);
            
            using var reader = await cmd.ExecuteReaderAsync();
            
            var products = new List<object>();
            while (await reader.ReadAsync())
            {
                products.Add(new
                {
                    ProductName = reader.GetString(0),
                    SalesCount = reader.GetInt32(1),
                    TotalRevenue = reader.GetDecimal(2),
                    MarketShare = "25%" // Упрощенный расчет
                });
            }
            
            if (products.Count > 0)
                return Results.Ok(products);
        }
        catch
        {
            // Если таблица sales не имеет product_name, используем тестовые данные
        }
        
        // Тестовые данные
        var topProducts = new[]
        {
            new { ProductName = "Кофе Латте", SalesCount = 150, TotalRevenue = 7500.00m, MarketShare = "28.5%" },
            new { ProductName = "Капучино", SalesCount = 120, TotalRevenue = 6000.00m, MarketShare = "22.8%" },
            new { ProductName = "Эспрессо", SalesCount = 80, TotalRevenue = 4000.00m, MarketShare = "15.2%" },
            new { ProductName = "Чай черный", SalesCount = 60, TotalRevenue = 1800.00m, MarketShare = "6.8%" },
            new { ProductName = "Шоколад", SalesCount = 45, TotalRevenue = 2250.00m, MarketShare = "4.3%" }
        };
        
        return Results.Ok(topProducts.Take(limit.Value));
    }
    catch (Exception ex)
    {
        return Results.Problem($"Ошибка: {ex.Message}");
    }
}

async Task<IResult> GetNetworkStats()
{
    try
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        
        // Общее количество аппаратов
        var totalMachinesCmd = new NpgsqlCommand("SELECT COUNT(*) FROM vending_machines", connection);
        var totalMachines = (long)await totalMachinesCmd.ExecuteScalarAsync();
        
        // Активные аппараты
        var activeMachinesCmd = new NpgsqlCommand("SELECT COUNT(*) FROM vending_machines WHERE status = 'Активен' OR status = 'Работает'", connection);
        var activeMachines = (long)await activeMachinesCmd.ExecuteScalarAsync();
        
        // Общие продажи за сегодня
        var todaySalesCmd = new NpgsqlCommand("SELECT COALESCE(SUM(amount), 0) FROM sales WHERE DATE(sale_date) = CURRENT_DATE", connection);
        var todaySales = await todaySalesCmd.ExecuteScalarAsync() as decimal? ?? 0;
        
        // Общие продажи за месяц
        var monthSalesCmd = new NpgsqlCommand("SELECT COALESCE(SUM(amount), 0) FROM sales WHERE EXTRACT(MONTH FROM sale_date) = EXTRACT(MONTH FROM CURRENT_DATE)", connection);
        var monthSales = await monthSalesCmd.ExecuteScalarAsync() as decimal? ?? 0;
        
        // Общее количество продаж
        var totalSalesCmd = new NpgsqlCommand("SELECT COUNT(*) FROM sales WHERE sale_date >= CURRENT_DATE - INTERVAL '10 days'", connection);
        var totalSalesCount = (long)await totalSalesCmd.ExecuteScalarAsync();
        
        return Results.Ok(new
        {
            TotalMachines = totalMachines,
            ActiveMachines = activeMachines,
            TodaySales = todaySales,
            MonthSales = monthSales,
            TotalSalesCount = totalSalesCount,
            Efficiency = totalMachines > 0 ? (double)activeMachines / totalMachines * 100 : 0
        });
    }
    catch (Exception ex)
    {
        // Возвращаем тестовые данные при ошибке
        return Results.Ok(new
        {
            TotalMachines = 30,
            ActiveMachines = 24,
            TodaySales = 25430,
            MonthSales = 347000,
            TotalSalesCount = 347,
            Efficiency = 80.0
        });
    }
}

// 📌 ENDPOINTS (ПОСЛЕ ВСЕХ МЕТОДОВ)
app.MapGet("/", () => "Вендинг API работает! 🚀");
app.MapGet("/api/machines", GetMachines);
app.MapGet("/api/machines/{id}", GetMachineById);
app.MapGet("/api/sales", GetSales);
app.MapGet("/api/machines/{id}/sales", GetMachineSales);
app.MapGet("/api/maintenance", GetMaintenanceRecords);

// 📊 ЭНДПОИНТЫ ОТЧЕТОВ
app.MapGet("/api/reports/sales", (string? period) => GetSalesReport(period));
app.MapGet("/api/reports/topproducts", (int? limit) => GetTopProducts(limit));
app.MapGet("/api/reports/networkstats", GetNetworkStats);

app.Run();