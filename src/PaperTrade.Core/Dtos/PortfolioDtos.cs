using System.ComponentModel.DataAnnotations;

namespace PaperTrade.Core.Dtos;

public record PortfolioSummaryDto(
    int Id,
    string Name,
    decimal StartingCash,
    decimal CashBalance,
    int OpenTrades,
    DateTime CreatedAt);

public record PortfolioDetailDto(
    int Id,
    string Name,
    decimal StartingCash,
    decimal CashBalance,
    decimal OpenPositionsValue,
    decimal TotalValue,
    decimal RealisedPnl,
    decimal UnrealisedPnl,
    decimal ReturnPercent,
    List<TradeDto> OpenTrades);

public class CreatePortfolioDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Range(1000, 10_000_000)]
    public decimal StartingCash { get; set; } = 100_000;
}

public class UpdatePortfolioDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";
}