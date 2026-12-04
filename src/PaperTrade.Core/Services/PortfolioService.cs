using PaperTrade.Core.Common;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Interfaces;
using PaperTrade.Core.Mapping;

namespace PaperTrade.Core.Services;

public class PortfolioService(IPortfolioRepository portfolios, IPriceRepository prices, IUnitOfWork uow)
{
    public async Task<List<PortfolioSummaryDto>> GetMineAsync(string userId, CancellationToken ct = default)
    {
        var list = await portfolios.GetByUserAsync(userId, ct);
        return list.Select(p => p.ToSummaryDto()).ToList();
    }

    public async Task<Result<PortfolioDetailDto>> GetByIdAsync(int id, string userId, CancellationToken ct = default)
    {
        var portfolio = await portfolios.GetByIdAsync(id, ct);

 
        if (portfolio is null || portfolio.UserId != userId)
            return Result<PortfolioDetailDto>.NotFound($"Portfolio {id} not found.");

        return Result<PortfolioDetailDto>.Ok(await BuildDetailAsync(portfolio, ct));
    }

    public async Task<Result<PortfolioSummaryDto>> CreateAsync(string userId, CreatePortfolioDto dto, CancellationToken ct = default)
    {
        var portfolio = new Portfolio
        {
            UserId = userId,
            Name = dto.Name.Trim(),
            StartingCash = dto.StartingCash,
            CashBalance = dto.StartingCash
        };

        portfolios.Add(portfolio);
        await uow.SaveChangesAsync(ct);
        return Result<PortfolioSummaryDto>.Ok(portfolio.ToSummaryDto());
    }

    public async Task<Result<PortfolioSummaryDto>> RenameAsync(int id, string userId, UpdatePortfolioDto dto, CancellationToken ct = default)
    {
        var portfolio = await portfolios.GetByIdAsync(id, ct);
        if (portfolio is null || portfolio.UserId != userId)
            return Result<PortfolioSummaryDto>.NotFound($"Portfolio {id} not found.");

        portfolio.Name = dto.Name.Trim();
        await uow.SaveChangesAsync(ct);
        return Result<PortfolioSummaryDto>.Ok(portfolio.ToSummaryDto());
    }

    public async Task<Result<bool>> DeleteAsync(int id, string userId, CancellationToken ct = default)
    {
        var portfolio = await portfolios.GetByIdAsync(id, ct);
        if (portfolio is null || portfolio.UserId != userId)
            return Result<bool>.NotFound($"Portfolio {id} not found.");

        portfolios.Remove(portfolio);  
        await uow.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }

    private async Task<PortfolioDetailDto> BuildDetailAsync(Portfolio p, CancellationToken ct)
    {
        var openTrades = new List<TradeDto>();
        decimal openValue = 0, unrealised = 0;

        foreach (var trade in p.Trades.Where(t => t.Status == TradeStatus.Open))
        {
            var latest = await prices.GetLatestAsync(trade.AssetId, ct);
            var dto = trade.ToDto(latest?.Close);
            openTrades.Add(dto);
            unrealised += dto.Pnl;
            openValue += trade.ReservedCash + dto.Pnl;  
        }

        var realised = p.Trades
            .Where(t => t.Status == TradeStatus.Closed)
            .Sum(t => t.ToDto(null).Pnl);

        var total = p.CashBalance + openValue;
        var returnPercent = p.StartingCash == 0
            ? 0
            : Math.Round((total - p.StartingCash) / p.StartingCash * 100, 2);

        return new PortfolioDetailDto(
            p.Id, p.Name, p.StartingCash, p.CashBalance,
            openValue, total, realised, unrealised, returnPercent, openTrades);
    }
}