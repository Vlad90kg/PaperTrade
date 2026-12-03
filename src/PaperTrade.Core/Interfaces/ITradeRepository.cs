using PaperTrade.Core.Entities;
using PaperTrade.Core.Enums;

namespace PaperTrade.Core.Interfaces;

public interface ITradeRepository
{
    Task<Trade?> GetByIdAsync(int id, CancellationToken ct = default);            
    Task<List<Trade>> GetByPortfolioAsync(int portfolioId, TradeStatus? status = null, CancellationToken ct = default);
    void Add(Trade trade);
    void Remove(Trade trade);
}