using Microsoft.EntityFrameworkCore;
using PaperTrade.Core.Entities;

namespace PaperTrade.Infrastructure.Data;

public static class DataSeeder
{
    // Generates demo daily prices (random walk) so the API works without an external price API.
    public static async Task SeedPricesAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.PriceRecords.AnyAsync(ct)) return;   // only seed an empty table

        // starting prices per asset Id (see seeded Assets in AppDbContext)
        var startPrices = new Dictionary<int, decimal>
        {
            [1] = 230m,   // AAPL
            [2] = 110m,   // XOM
            [3] = 70m,    // SHEL
            [4] = 75m,    // Brent
            [5] = 2600m,  // Gold
            [6] = 6000m   // S&P 500 E-mini
        };

        var random = new Random(42);   
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var records = new List<PriceRecord>();

        foreach (var (assetId, start) in startPrices)
        {
            var price = start;
            for (var day = today.AddDays(-120); day <= today; day = day.AddDays(1))
            {
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;   // markets closed
                var change = (decimal)(random.NextDouble() * 0.04 - 0.02);              // -2% .. +2%
                price = Math.Round(price * (1 + change), 2);
                records.Add(new PriceRecord { AssetId = assetId, Date = day, Close = price });
            }
        }

        db.PriceRecords.AddRange(records);
        await db.SaveChangesAsync(ct);
    }
}