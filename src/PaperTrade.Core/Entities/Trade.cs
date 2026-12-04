using PaperTrade.Core.Enums;

namespace PaperTrade.Core.Entities;

public class Trade
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public Portfolio Portfolio { get; set; } = null!;
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;

    public TradeDirection Direction { get; set; }
    public decimal Quantity { get; set; }
    public decimal EntryPrice { get; set; }
    public decimal? ExitPrice { get; set; }       
    public decimal ReservedCash { get; set; } 
    public TradeStatus Status { get; set; } = TradeStatus.Open;
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
}