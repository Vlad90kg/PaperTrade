using Moq;
using PaperTrade.Core.Common;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Interfaces;
using PaperTrade.Core.Services;
using Xunit;

namespace PaperTrade.Tests;

public class TradingServiceTests
{
    private readonly Mock<IPortfolioRepository> _portfolios = new();
    private readonly Mock<ITradeRepository> _trades = new();
    private readonly Mock<IAssetRepository> _assets = new();
    private readonly Mock<IPriceRepository> _prices = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private readonly Portfolio _portfolio = new() { Id = 1, UserId = "user-1", Name = "Test", StartingCash = 1000m, CashBalance = 1000m };
    private readonly Asset _stock = new() { Id = 1, Symbol = "AAPL", Name = "Apple", Multiplier = 1m, MarginPercent = 1m };

    public TradingServiceTests()
    {
        _portfolios.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(_portfolio);
        _assets.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(_stock);
        _prices.Setup(r => r.GetLatestAsync(1, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new PriceRecord { AssetId = 1, Close = 100m, Date = new DateOnly(2026, 12, 1) });
        _uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    private TradingService CreateService() =>
        new(_portfolios.Object, _trades.Object, _assets.Object, _prices.Object, _uow.Object);

    [Fact]
    public async Task OpenTrade_WithEnoughCash_ReducesCashAndSavesOnce()
    {
        var dto = new OpenTradeDto { AssetId = 1, Direction = TradeDirection.Buy, Quantity = 5m };   // 5 * 100 = 500

        var result = await CreateService().OpenTradeAsync(1, "user-1", dto);

        Assert.True(result.IsSuccess);
        Assert.Equal(500m, _portfolio.CashBalance);
        _trades.Verify(r => r.Add(It.IsAny<Trade>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OpenTrade_WithoutEnoughCash_ReturnsValidationAndDoesNotSave()
    {
        var dto = new OpenTradeDto { AssetId = 1, Direction = TradeDirection.Buy, Quantity = 20m };  // 20 * 100 = 2000 > 1000

        var result = await CreateService().OpenTradeAsync(1, "user-1", dto);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal(1000m, _portfolio.CashBalance);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpenTrade_OnAnotherUsersPortfolio_ReturnsNotFound()
    {
        var dto = new OpenTradeDto { AssetId = 1, Direction = TradeDirection.Buy, Quantity = 1m };

        var result = await CreateService().OpenTradeAsync(1, "someone-else", dto);

        Assert.Equal(ErrorType.NotFound, result.Error);
    }

    [Fact]
    public async Task CloseTrade_WithProfit_ReturnsLockedCashPlusProfit()
    {
        _portfolio.CashBalance = 500m;
        var trade = new Trade
        {
            Id = 7, Portfolio = _portfolio, PortfolioId = 1, Asset = _stock, AssetId = 1,
            Direction = TradeDirection.Buy, Quantity = 5m, EntryPrice = 100m, ReservedCash = 500m, Status = TradeStatus.Open
        };
        _trades.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(trade);
        _prices.Setup(r => r.GetLatestAsync(1, It.IsAny<CancellationToken>()))
               .ReturnsAsync(new PriceRecord { AssetId = 1, Close = 110m, Date = new DateOnly(2026, 12, 2) });

        var result = await CreateService().CloseTradeAsync(7, "user-1");

        Assert.True(result.IsSuccess);
        Assert.Equal(50m, result.Value!.Pnl);                 // (110 - 100) * 5
        Assert.Equal(1050m, _portfolio.CashBalance);          // 500 + 500 locked + 50 profit
        Assert.Equal(TradeStatus.Closed, trade.Status);
    }

    [Fact]
    public async Task CloseTrade_AlreadyClosed_ReturnsConflict()
    {
        var trade = new Trade { Id = 8, Portfolio = _portfolio, Asset = _stock, Status = TradeStatus.Closed };
        _trades.Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>())).ReturnsAsync(trade);

        var result = await CreateService().CloseTradeAsync(8, "user-1");

        Assert.Equal(ErrorType.Conflict, result.Error);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}