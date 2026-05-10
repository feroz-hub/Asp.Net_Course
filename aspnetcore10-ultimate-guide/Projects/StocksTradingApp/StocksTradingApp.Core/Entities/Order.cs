namespace StocksTradingApp.Core.Entities;

/// <summary>The side of an order — buying or selling.</summary>
public enum OrderSide
{
    Buy,
    Sell
}

/// <summary>
/// Represents a buy/sell order placed by a user.
/// </summary>
public sealed class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Symbol { get; init; }
    public required OrderSide Side { get; init; }
    public required int Quantity { get; init; }
    public required decimal Price { get; init; }
    public DateTimeOffset PlacedAt { get; init; } = DateTimeOffset.UtcNow;
    public required string UserId { get; init; }
}
