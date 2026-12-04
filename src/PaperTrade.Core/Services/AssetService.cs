using PaperTrade.Core.Common;
using PaperTrade.Core.Dtos;
using PaperTrade.Core.Entities;
using PaperTrade.Core.Interfaces;
using PaperTrade.Core.Mapping;

namespace PaperTrade.Core.Services;

public class AssetService(IAssetRepository assets, IPriceRepository prices, IUnitOfWork uow)
{
    public async Task<List<AssetDto>> GetAllAsync(string? assetType, CancellationToken ct = default)
    {
        var list = await assets.GetAllAsync(assetType, ct);
        var result = new List<AssetDto>();
        foreach (var asset in list)
            result.Add(asset.ToDto(await prices.GetLatestAsync(asset.Id, ct))); 
        return result;
    }

    public async Task<Result<AssetDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var asset = await assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result<AssetDto>.NotFound($"Asset {id} not found.");

        return Result<AssetDto>.Ok(asset.ToDto(await prices.GetLatestAsync(id, ct)));
    }

    public async Task<Result<AssetDto>> CreateAsync(CreateAssetDto dto, CancellationToken ct = default)
    {
        var symbol = dto.Symbol.Trim().ToUpperInvariant();

        if (await assets.SymbolExistsAsync(symbol, ct))
            return Result<AssetDto>.Conflict($"Asset with symbol {symbol} already exists.");

        if (!await assets.AssetTypeExistsAsync(dto.AssetTypeId, ct))
            return Result<AssetDto>.Invalid($"Asset type {dto.AssetTypeId} does not exist.");

        var asset = new Asset
        {
            Symbol = symbol,
            Name = dto.Name.Trim(),
            AssetTypeId = dto.AssetTypeId,
            Multiplier = dto.Multiplier,
            MarginPercent = dto.MarginPercent
        };

        assets.Add(asset);
        await uow.SaveChangesAsync(ct);
        return await GetByIdAsync(asset.Id, ct);   
    }

    public async Task<Result<AssetDto>> UpdateAsync(int id, UpdateAssetDto dto, CancellationToken ct = default)
    {
        var asset = await assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result<AssetDto>.NotFound($"Asset {id} not found.");

        asset.Name = dto.Name.Trim();
        asset.Multiplier = dto.Multiplier;
        asset.MarginPercent = dto.MarginPercent;
        await uow.SaveChangesAsync(ct);

        return Result<AssetDto>.Ok(asset.ToDto(await prices.GetLatestAsync(id, ct)));
    }

    public async Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default)
    {
        var asset = await assets.GetByIdAsync(id, ct);
        if (asset is null)
            return Result<bool>.NotFound($"Asset {id} not found.");

        if (await assets.HasTradesAsync(id, ct))
            return Result<bool>.Conflict("Asset has trades and cannot be deleted.");

        assets.Remove(asset);
        await uow.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<PriceDto>>> GetPricesAsync(int id, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        if (await assets.GetByIdAsync(id, ct) is null)
            return Result<List<PriceDto>>.NotFound($"Asset {id} not found.");

        var end = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? end.AddDays(-30); 
        if (start > end)
            return Result<List<PriceDto>>.Invalid("'from' must be before 'to'.");

        var list = await prices.GetRangeAsync(id, start, end, ct);
        return Result<List<PriceDto>>.Ok(list.Select(p => p.ToDto()).ToList());
    }
}