namespace PaperTrade.Core.Entities;

public class PriceRecord
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public DateOnly Date { get; set; }
    public decimal Close { get; set; }
}