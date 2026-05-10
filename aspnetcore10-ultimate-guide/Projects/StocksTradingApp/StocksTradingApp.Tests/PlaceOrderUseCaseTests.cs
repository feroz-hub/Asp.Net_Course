using StocksTradingApp.Core.Entities;
using StocksTradingApp.Core.UseCases;
using StocksTradingApp.Infrastructure.Repositories;

namespace StocksTradingApp.Tests;

/// <summary>
/// Smoke tests for the PlaceOrderUseCase. Replace these with xUnit + Moq tests
/// once the test packages are restored.
/// </summary>
public static class PlaceOrderUseCaseTests
{
    public static async Task<bool> ItRejectsZeroQuantity()
    {
        var sut = new PlaceOrderUseCase(new InMemoryOrderRepository());
        try
        {
            await sut.ExecuteAsync(new Order
            {
                Symbol = "MSFT",
                Side = OrderSide.Buy,
                Quantity = 0,
                Price = 100m,
                UserId = "u1"
            });
            return false;
        }
        catch (ArgumentException) { return true; }
    }
}
