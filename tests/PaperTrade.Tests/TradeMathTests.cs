using PaperTrade.Core.Enums;
using PaperTrade.Core.Services;
using Xunit;

namespace PaperTrade.Tests;

public class TradeMathTests
{
    [Fact]
    public void RequiredCash_Stock_PaysFullPrice() =>
        Assert.Equal(1000m, TradeMath.RequiredCash(price: 100m, quantity: 10m, multiplier: 1m, marginPercent: 1m));

    [Fact]
    public void RequiredCash_Future_PaysMarginOnly() =>
        // 1 Brent contract at 75: 75 * 1 * 1000 barrels * 10% margin = 7,500
        Assert.Equal(7500m, TradeMath.RequiredCash(price: 75m, quantity: 1m, multiplier: 1000m, marginPercent: 0.10m));

    [Theory]
    [InlineData(TradeDirection.Buy, 100, 110, 500)]    // long, price up   -> profit
    [InlineData(TradeDirection.Buy, 100, 90, -500)]    // long, price down -> loss
    [InlineData(TradeDirection.Sell, 100, 90, 500)]    // short, price down -> profit
    [InlineData(TradeDirection.Sell, 100, 110, -500)]  // short, price up   -> loss
    public void Pnl_WorksForLongAndShort(TradeDirection direction, double entry, double exit, double expected) =>
        Assert.Equal((decimal)expected, TradeMath.Pnl(direction, (decimal)entry, (decimal)exit, quantity: 50m, multiplier: 1m));
}