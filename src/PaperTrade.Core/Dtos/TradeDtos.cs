using System.ComponentModel.DataAnnotations;
using PaperTrade.Core.Enums;

namespace PaperTrade.Core.Dtos;

public record TradeDto(
    int Id,
    int PortfolioId,
    int AssetId,
    string Symbol,
    string Direction,
    decimal Quantity,
    decimal EntryPrice,
    decimal? ExitPrice,
    decimal? CurrentPrice,
    decimal ReservedCash,
    decimal Pnl,
    string Status,
    DateTime OpenedAt,
    DateTime? ClosedAt);

public class OpenTradeDto
{
    [Range(1, int.MaxValue)]
    public int AssetId { get; set; }

    public TradeDirection Direction { get; set; }   // "Buy" or "Sell"

    [Range(0.0001, 1_000_000)]
    public decimal Quantity { get; set; }
}