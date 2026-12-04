namespace PaperTrade.Core.Entities;

public class AssetType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Asset> Assets { get; set; } = new();   
}