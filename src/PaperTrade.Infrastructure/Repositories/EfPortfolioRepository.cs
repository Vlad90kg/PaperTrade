using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Data;

namespace PaperTrade.Infrastructure.Repositories;

public class EfPortfolioRepository(AppDbContext db) : IPortfolioRepository
{
    public Task<List<Portfolio>> GetByUserAsync(string userId, CancellationToken ct = default) =>
        db.Portfolios.Where(p => p.UserId == userId)
            .Include(p => p.Trades).ThenInclude(t => t.Asset)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync(ct);

    public Task<Portfolio?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Portfolios.Include(p => p.Trades).ThenInclude(t => t.Asset)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Portfolio>> GetAllWithTradesAsync(CancellationToken ct = default) =>
        db.Portfolios.Include(p => p.Trades).ThenInclude(t => t.Asset)
            .AsNoTracking()         
            .ToListAsync(ct);

    public void Add(Portfolio portfolio) => db.Portfolios.Add(portfolio);
    public void Remove(Portfolio portfolio) => db.Portfolios.Remove(portfolio);
}