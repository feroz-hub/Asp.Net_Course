using StocksTradingApp.Core.Entities;

namespace StocksTradingApp.Core.UseCases;

/// <summary>
/// Encapsulates the "place an order" use case. Keeps controllers thin.
/// </summary>
public sealed class PlaceOrderUseCase
{
    private readonly IOrderRepository _orders;

    public PlaceOrderUseCase(IOrderRepository orders) => _orders = orders;

    /// <summary>Validates and persists a new order.</summary>
    public async Task<Order> ExecuteAsync(Order order, CancellationToken ct = default)
    {
        if (order.Quantity <= 0) throw new ArgumentException("Quantity must be > 0.");
        if (order.Price <= 0)    throw new ArgumentException("Price must be > 0.");

        await _orders.AddAsync(order, ct);
        return order;
    }
}

/// <summary>Persistence boundary for orders.</summary>
public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetForUserAsync(string userId, CancellationToken ct = default);
}
