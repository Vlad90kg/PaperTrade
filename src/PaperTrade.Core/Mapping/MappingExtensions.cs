using PaperTrade.Core.Dtos;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Services;

namespace PaperTrade.Core.Mapping;

public static class MappingExtensions
{
    public static AssetDto ToDto(this Asset asset, PriceRecord? latestPrice) =>
        new(asset.Id,
            asset.Symbol,
            asset.Name,
            asset.AssetType?.Name ?? "",
            asset.Multiplier,
            asset.MarginPercent,
            latestPrice?.Close,
            latestPrice?.Date);

    public static PriceDto ToDto(this PriceRecord price) => new(price.Date, price.Close);

    public static PortfolioSummaryDto ToSummaryDto(this Portfolio p) =>
        new(p.Id,
            p.Name,
            p.StartingCash,
            p.CashBalance,
            p.Trades.Count(t => t.Status == TradeStatus.Open),
            p.CreatedAt);

    public static TradeDto ToDto(this Trade t, decimal? currentPrice)
    {
        var multiplier = t.Asset?.Multiplier ?? 1;

        decimal pnl = 0;
        if (t.Status == TradeStatus.Closed && t.ExitPrice is not null)
            pnl = TradeMath.Pnl(t.Direction, t.EntryPrice, t.ExitPrice.Value, t.Quantity, multiplier);       // realised
        else if (t.Status == TradeStatus.Open && currentPrice is not null)
            pnl = TradeMath.Pnl(t.Direction, t.EntryPrice, currentPrice.Value, t.Quantity, multiplier);      // unrealised

        return new TradeDto(
            t.Id,
            t.PortfolioId,
            t.AssetId,
            t.Asset?.Symbol ?? "",
            t.Direction.ToString(),
            t.Quantity,
            t.EntryPrice,
            t.ExitPrice,
            t.Status == TradeStatus.Open ? currentPrice : null,
            t.ReservedCash,
            pnl,
            t.Status.ToString(),
            t.OpenedAt,
            t.ClosedAt);
    }
}