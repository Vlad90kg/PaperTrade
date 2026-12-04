using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Services;

namespace PaperTrade.Api.Controllers;

[Route("api/trades")]
[Authorize]
public class TradesController(TradingService trading) : ApiControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TradeDto>> Get(int id, CancellationToken ct)
    {
        var result = await trading.GetTradeAsync(id, UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpPut("{id:int}/close")]
    public async Task<ActionResult<TradeDto>> Close(int id, CancellationToken ct)
    {
        var result = await trading.CloseTradeAsync(id, UserId, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await trading.DeleteTradeAsync(id, UserId, ct);
        return result.IsSuccess ? NoContent() : FromError(result);
    }
}