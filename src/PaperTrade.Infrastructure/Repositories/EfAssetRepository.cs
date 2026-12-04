using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Data;

namespace PaperTrade.Infrastructure.Repositories;

public class EfAssetRepository(AppDbContext db) : IAssetRepository
{
    public Task<List<Asset>> GetAllAsync(string? assetType = null, CancellationToken ct = default)
    {
        var query = db.Assets.Include(a => a.AssetType).AsQueryable();
        if (!string.IsNullOrWhiteSpace(assetType))
            query = query.Where(a => a.AssetType.Name.ToLower() == assetType.ToLower());
        return query.OrderBy(a => a.Symbol).ToListAsync(ct);
    }

    public Task<Asset?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Assets.Include(a => a.AssetType).FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<bool> SymbolExistsAsync(string symbol, CancellationToken ct = default) =>
        db.Assets.AnyAsync(a => a.Symbol == symbol, ct);

    public Task<bool> AssetTypeExistsAsync(int assetTypeId, CancellationToken ct = default) =>
        db.AssetTypes.AnyAsync(t => t.Id == assetTypeId, ct);

    public Task<bool> HasTradesAsync(int assetId, CancellationToken ct = default) =>
        db.Trades.AnyAsync(t => t.AssetId == assetId, ct);

    public void Add(Asset asset) => db.Assets.Add(asset);
    public void Remove(Asset asset) => db.Assets.Remove(asset);
}