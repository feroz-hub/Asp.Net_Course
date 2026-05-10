using StocksTradingApp.Core.Entities;
using StocksTradingApp.Core.UseCases;

namespace StocksTradingApp.Infrastructure.Repositories;

/// <summary>In-memory repository for early scaffolding; swap to EF later.</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        _orders.Add(order);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Order>> GetForUserAsync(string userId, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<Order>>(_orders.Where(o => o.UserId == userId).ToList());
}
