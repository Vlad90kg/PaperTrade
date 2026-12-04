using Microsoft.Extensions.Caching.Memory;
using Moq;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Repositories;
using Xunit;

namespace PaperTrade.Tests;

// Tests the Decorator: the cache must stop repeated calls from reaching the real repository.
public class CachedPriceRepositoryTests
{
    private readonly Mock<IPriceRepository> _inner = new();
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());

    public CachedPriceRepositoryTests()
    {
        _inner.Setup(r => r.GetLatestAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PriceRecord { AssetId = 1, Close = 100m, Date = new DateOnly(2026, 12, 1) });
        _inner.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<PriceRecord>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task GetLatest_CalledTwice_CallsInnerRepositoryOnce()
    {
        var repo = new CachedPriceRepository(_inner.Object, _cache);

        var first = await repo.GetLatestAsync(1);
        var second = await repo.GetLatestAsync(1);

        Assert.Equal(100m, first!.Close);
        Assert.Same(first, second);
        _inner.Verify(r => r.GetLatestAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddRange_ClearsCachedPriceForThatAsset()
    {
        var repo = new CachedPriceRepository(_inner.Object, _cache);

        await repo.GetLatestAsync(1);                                                     // cached
        await repo.AddRangeAsync([new PriceRecord { AssetId = 1, Close = 105m, Date = new DateOnly(2026, 12, 2) }]);
        await repo.GetLatestAsync(1);                                                     // cache cleared -> inner again

        _inner.Verify(r => r.GetLatestAsync(1, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }
}