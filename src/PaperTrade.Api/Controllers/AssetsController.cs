using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Services;

namespace PaperTrade.Api.Controllers;

[Route("api/assets")]
public class AssetsController(AssetService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AssetDto>>> GetAll([FromQuery] string? type, CancellationToken ct) =>
        Ok(await service.GetAllAsync(type, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetDto>> Get(int id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpGet("{id:int}/prices")]
    public async Task<ActionResult<List<PriceDto>>> GetPrices(int id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var result = await service.GetPricesAsync(id, from, to, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssetDto>> Create(CreateAssetDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(dto, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value)
            : FromError(result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssetDto>> Update(int id, UpdateAssetDto dto, CancellationToken ct)
    {
        var result = await service.UpdateAsync(id, dto, ct);
        return result.IsSuccess ? Ok(result.Value) : FromError(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.DeleteAsync(id, ct);
        return result.IsSuccess ? NoContent() : FromError(result);
    }
}