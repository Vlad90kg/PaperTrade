namespace PaperTrade.Core.Entities;

public class Portfolio
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";   
    public string Name { get; set; } = "";
    public decimal StartingCash { get; set; }
    public decimal CashBalance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Trade> Trades { get; set; } = new();   
}