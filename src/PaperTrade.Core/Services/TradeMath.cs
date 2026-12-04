using PaperTrade.Core.Enums;

namespace PaperTrade.Core.Services;

public static class TradeMath
{
    
    public static decimal RequiredCash(decimal price, decimal quantity, decimal multiplier, decimal marginPercent) =>
        Math.Round(price * quantity * multiplier * marginPercent, 2);

    public static decimal Pnl(TradeDirection direction, decimal entryPrice, decimal exitPrice, decimal quantity, decimal multiplier) =>
        Math.Round((exitPrice - entryPrice) * quantity * multiplier * (int)direction, 2);
}