using StocksTradingApp.Core.Entities;

namespace StocksTradingApp.Core.UseCases;

/// <summary>
/// Fetches live stock quotes. Implemented in the Infrastructure layer.
/// </summary>
public interface IStockQuoteService
{
    /// <summary>Returns a single stock quote by symbol.</summary>
    Task<Stock?> GetQuoteAsync(string symbol, CancellationToken ct = default);
}
