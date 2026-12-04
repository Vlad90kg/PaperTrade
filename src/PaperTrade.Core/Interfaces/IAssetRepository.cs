using PaperTrade.Core.Entities;

namespace PaperTrade.Core.Interfaces;

public interface IAssetRepository
{
    Task<List<Asset>> GetAllAsync(string? assetType = null, CancellationToken ct = default);
    Task<Asset?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> SymbolExistsAsync(string symbol, CancellationToken ct = default);
    Task<bool> AssetTypeExistsAsync(int assetTypeId, CancellationToken ct = default);
    Task<bool> HasTradesAsync(int assetId, CancellationToken ct = default);
    void Add(Asset asset);
    void Remove(Asset asset);
}