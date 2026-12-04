using Microsoft.Extensions.Caching.Memory;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;

namespace PaperTrade.Infrastructure.Repositories;


public class CachedPriceRepository(IPriceRepository inner, IMemoryCache cache) : IPriceRepository
{
    private static string LatestKey(int assetId) => $"price:latest:{assetId}";

    public async Task<PriceRecord?> GetLatestAsync(int assetId, CancellationToken ct = default)
    {
        if (cache.TryGetValue(LatestKey(assetId), out PriceRecord? cached))
            return cached;                                     

        var price = await inner.GetLatestAsync(assetId, ct);  
        if (price is not null)
            cache.Set(LatestKey(assetId), price, TimeSpan.FromMinutes(10));
        return price;
    }

    public Task<List<PriceRecord>> GetRangeAsync(int assetId, DateOnly from, DateOnly to, CancellationToken ct = default) =>
        inner.GetRangeAsync(assetId, from, to, ct);

    public async Task AddRangeAsync(IEnumerable<PriceRecord> prices, CancellationToken ct = default)
    {
        var list = prices.ToList();
        await inner.AddRangeAsync(list, ct);
        foreach (var assetId in list.Select(p => p.AssetId).Distinct())
            cache.Remove(LatestKey(assetId));                  
    }
}