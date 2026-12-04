using PaperTrade.Core.Common;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Interfaces;
using PaperTrade.Core.Mapping;

namespace PaperTrade.Core.Services;

public class TradingService(
    IPortfolioRepository portfolios,
    ITradeRepository trades,
    IAssetRepository assets,
    IPriceRepository prices,
    IUnitOfWork uow)
{
    public async Task<Result<List<TradeDto>>> GetTradesAsync(int portfolioId, string userId, TradeStatus? status, CancellationToken ct = default)
    {
        var portfolio = await portfolios.GetByIdAsync(portfolioId, ct);
        if (portfolio is null || portfolio.UserId != userId)
            return Result<List<TradeDto>>.NotFound($"Portfolio {portfolioId} not found.");

        var list = await trades.GetByPortfolioAsync(portfolioId, status, ct);
        var result = new List<TradeDto>();
        foreach (var trade in list)
        {
            decimal? current = trade.Status == TradeStatus.Open
                ? (await prices.GetLatestAsync(trade.AssetId, ct))?.Close
                : null;
            result.Add(trade.ToDto(current));
        }
        return Result<List<TradeDto>>.Ok(result);
    }

    public async Task<Result<TradeDto>> GetTradeAsync(int tradeId, string userId, CancellationToken ct = default)
    {
        var trade = await trades.GetByIdAsync(tradeId, ct);
        if (trade is null || trade.Portfolio.UserId != userId)
            return Result<TradeDto>.NotFound($"Trade {tradeId} not found.");

        decimal? current = trade.Status == TradeStatus.Open
            ? (await prices.GetLatestAsync(trade.AssetId, ct))?.Close
            : null;
        return Result<TradeDto>.Ok(trade.ToDto(current));
    }

    public async Task<Result<TradeDto>> OpenTradeAsync(int portfolioId, string userId, OpenTradeDto dto, CancellationToken ct = default)
    {
        var portfolio = await portfolios.GetByIdAsync(portfolioId, ct);
        if (portfolio is null || portfolio.UserId != userId)
            return Result<TradeDto>.NotFound($"Portfolio {portfolioId} not found.");

        if (!Enum.IsDefined(dto.Direction))
            return Result<TradeDto>.Invalid("Direction must be Buy or Sell.");
        if (dto.Quantity <= 0)
            return Result<TradeDto>.Invalid("Quantity must be greater than 0.");

        var asset = await assets.GetByIdAsync(dto.AssetId, ct);
        if (asset is null)
            return Result<TradeDto>.NotFound($"Asset {dto.AssetId} not found.");

        var price = await prices.GetLatestAsync(asset.Id, ct);
        if (price is null)
            return Result<TradeDto>.Invalid($"No price available for {asset.Symbol}.");

        var required = TradeMath.RequiredCash(price.Close, dto.Quantity, asset.Multiplier, asset.MarginPercent);
        if (portfolio.CashBalance < required)
            return Result<TradeDto>.Invalid(
                $"Not enough cash: this trade needs {required:N2}, available {portfolio.CashBalance:N2}.");

        var trade = new Trade
        {
            PortfolioId = portfolio.Id,
            AssetId = asset.Id,
            Asset = asset,
            Direction = dto.Direction,
            Quantity = dto.Quantity,
            EntryPrice = price.Close,
            ReservedCash = required
        };

        portfolio.CashBalance -= required;   
        trades.Add(trade);                   
        await uow.SaveChangesAsync(ct);      

        return Result<TradeDto>.Ok(trade.ToDto(price.Close));
    }

    public async Task<Result<TradeDto>> CloseTradeAsync(int tradeId, string userId, CancellationToken ct = default)
    {
        var trade = await trades.GetByIdAsync(tradeId, ct);
        if (trade is null || trade.Portfolio.UserId != userId)
            return Result<TradeDto>.NotFound($"Trade {tradeId} not found.");

        if (trade.Status == TradeStatus.Closed)
            return Result<TradeDto>.Conflict("Trade is already closed.");

        var price = await prices.GetLatestAsync(trade.AssetId, ct);
        if (price is null)
            return Result<TradeDto>.Invalid($"No price available for {trade.Asset.Symbol}.");

        var pnl = TradeMath.Pnl(trade.Direction, trade.EntryPrice, price.Close, trade.Quantity, trade.Asset.Multiplier);

        trade.ExitPrice = price.Close;
        trade.Status = TradeStatus.Closed;
        trade.ClosedAt = DateTime.UtcNow;
        trade.Portfolio.CashBalance += trade.ReservedCash + pnl;   

        await uow.SaveChangesAsync(ct);
        return Result<TradeDto>.Ok(trade.ToDto(null));
    }

    public async Task<Result<bool>> DeleteTradeAsync(int tradeId, string userId, CancellationToken ct = default)
    {
        var trade = await trades.GetByIdAsync(tradeId, ct);
        if (trade is null || trade.Portfolio.UserId != userId)
            return Result<bool>.NotFound($"Trade {tradeId} not found.");

        if (trade.Status == TradeStatus.Closed)
            return Result<bool>.Conflict("Closed trades are kept as history and cannot be deleted.");

        trade.Portfolio.CashBalance += trade.ReservedCash;
        trades.Remove(trade);
        await uow.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }
}