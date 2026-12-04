using PaperTrade.Core.Entities;

namespace PaperTrade.Core.Interfaces;

public interface IPortfolioRepository
{
    Task<List<Portfolio>> GetByUserAsync(string userId, CancellationToken ct = default);
    Task<Portfolio?> GetByIdAsync(int id, CancellationToken ct = default);          // includes trades + assets
    Task<List<Portfolio>> GetAllWithTradesAsync(CancellationToken ct = default);    // for the leaderboard
    void Add(Portfolio portfolio);
    void Remove(Portfolio portfolio);
}
