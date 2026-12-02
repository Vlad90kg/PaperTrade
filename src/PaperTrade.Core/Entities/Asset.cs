namespace PaperTrade.Core.Entities;

public class Asset
{
    public int Id { get; set; }
    public string Symbol { get; set; } = "";
    public string Name { get; set; } = "";
    public int AssetTypeId { get; set; }
    public AssetType AssetType { get; set; } = null!;

    public decimal Multiplier { get; set; } = 1;
    public decimal MarginPercent { get; set; } = 1;

    public List<PriceRecord> Prices { get; set; } = new();   
    public List<Trade> Trades { get; set; } = new();         
}