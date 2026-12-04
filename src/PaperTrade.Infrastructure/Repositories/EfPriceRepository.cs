using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Data;

namespace PaperTrade.Infrastructure.Repositories;

public class EfPriceRepository(AppDbContext db) : IPriceRepository
{
    public Task<PriceRecord?> GetLatestAsync(int assetId, CancellationToken ct = default) =>
        db.PriceRecords.AsNoTracking()
            .Where(p => p.AssetId == assetId)
            .OrderByDescending(p => p.Date)
            .FirstOrDefaultAsync(ct);

    public Task<List<PriceRecord>> GetRangeAsync(int assetId, DateOnly from, DateOnly to, CancellationToken ct = default) =>
        db.PriceRecords.AsNoTracking()
            .Where(p => p.AssetId == assetId && p.Date >= from && p.Date <= to)
            .OrderBy(p => p.Date)
            .ToListAsync(ct);

    public async Task AddRangeAsync(IEnumerable<PriceRecord> prices, CancellationToken ct = default)
    {
        db.PriceRecords.AddRange(prices);
        await db.SaveChangesAsync(ct);
    }
}