namespace StocksTradingApp.Core.Entities;

/// <summary>
/// Represents a tradable stock symbol and its current quote.
/// Persistence-ignorant: contains no EF Core or framework attributes.
/// </summary>
public sealed class Stock
{
    /// <summary>Unique ticker symbol (e.g. "MSFT").</summary>
    public required string Symbol { get; init; }

    /// <summary>Issuer / company name.</summary>
    public required string CompanyName { get; init; }

    /// <summary>Last traded price.</summary>
    public decimal LastPrice { get; set; }
}
