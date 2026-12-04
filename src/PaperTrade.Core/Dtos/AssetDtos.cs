using System.ComponentModel.DataAnnotations;

namespace PaperTrade.Core.Dtos;

public record AssetDto(
    int Id,
    string Symbol,
    string Name,
    string AssetType,
    decimal Multiplier,
    decimal MarginPercent,
    decimal? LatestPrice,
    DateOnly? LatestPriceDate);

public record PriceDto(DateOnly Date, decimal Close);

public class CreateAssetDto
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string Symbol { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int AssetTypeId { get; set; }

    [Range(0.0001, 1_000_000)]
    public decimal Multiplier { get; set; } = 1;

    [Range(0.01, 1)]
    public decimal MarginPercent { get; set; } = 1;
}

public class UpdateAssetDto
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = "";

    [Range(0.0001, 1_000_000)]
    public decimal Multiplier { get; set; } = 1;

    [Range(0.01, 1)]
    public decimal MarginPercent { get; set; } = 1;
}