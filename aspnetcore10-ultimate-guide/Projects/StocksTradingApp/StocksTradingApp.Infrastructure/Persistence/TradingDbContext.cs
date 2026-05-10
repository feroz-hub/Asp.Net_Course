using StocksTradingApp.Core.Entities;

namespace StocksTradingApp.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for trading data.
/// Replace this stub with the real Microsoft.EntityFrameworkCore.DbContext implementation
/// once the EF packages are restored on the target machine.
/// </summary>
public class TradingDbContext
{
    public List<Stock> Stocks { get; } = new();
    public List<Order> Orders { get; } = new();
}
