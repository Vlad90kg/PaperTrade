using PaperTrade.Core.Entities;

namespace PaperTrade.Core.Interfaces;

public interface IPriceRepository
{
    Task<PriceRecord?> GetLatestAsync(int assetId, CancellationToken ct = default);
    Task<List<PriceRecord>> GetRangeAsync(int assetId, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<PriceRecord> prices, CancellationToken ct = default);   
}