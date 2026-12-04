using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Enums;
using PaperTrade.Core.Services;

namespace PaperTrade.Api.Controllers;

[Route("api/portfolios")]
[Authorize]   
public class PortfoliosController(PortfolioService portfolios, TradingService trading) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PortfolioSummaryDto>>> GetMine(CancellationToken ct) =>
        Ok(await portfolios.GetMineAsync(UserId, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PortfolioDetailDto>> Get(int id, CancellationToken ct)
    {
        var result = await portfolios.GetByIdAsync(id, UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpPost]
    public async Task<ActionResult<PortfolioSummaryDto>> Create(CreatePortfolioDto dto, CancellationToken ct)
    {
        var result = await portfolios.CreateAsync(UserId, dto, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : FromError(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PortfolioSummaryDto>> Rename(int id, UpdatePortfolioDto dto, CancellationToken ct)
    {
        var result = await portfolios.RenameAsync(id, UserId, dto, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await portfolios.DeleteAsync(id, UserId, ct);
        return result.IsSuccess ? NoContent() : FromError(result);
    }

    [HttpGet("{id:int}/trades")]
    public async Task<ActionResult<List<TradeDto>>> GetTrades(int id, [FromQuery] TradeStatus? status, CancellationToken ct)
    {
        var result = await trading.GetTradesAsync(id, UserId, status, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpPost("{id:int}/trades")]
    public async Task<ActionResult<TradeDto>> OpenTrade(int id, OpenTradeDto dto, CancellationToken ct)
    {
        var result = await trading.OpenTradeAsync(id, UserId, dto, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(TradesController.Get), "Trades", new { id = result.Value!.Id }, result.Value)
            : FromError(result);
    }
}