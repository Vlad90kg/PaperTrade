using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Data;

namespace PaperTrade.Infrastructure.Repositories;

public class EfTradeRepository(AppDbContext db) : ITradeRepository
{
    public Task<Trade?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Trades.Include(t => t.Portfolio)
            .Include(t => t.Asset)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<List<Trade>> GetByPortfolioAsync(int portfolioId, TradeStatus? status = null, CancellationToken ct = default)
    {
        var query = db.Trades.Include(t => t.Asset).Where(t => t.PortfolioId == portfolioId);
        if (status is not null)
            query = query.Where(t => t.Status == status);
        return query.OrderByDescending(t => t.OpenedAt).ToListAsync(ct);
    }

    public void Add(Trade trade) => db.Trades.Add(trade);
    public void Remove(Trade trade) => db.Trades.Remove(trade);
}