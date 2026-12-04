using Microsoft.EntityFrameworkCore;
using PaperTrade.Infrastructure.Data;
using Microsoft.Extensions.Caching.Memory;
using PaperTrade.Core.Interfaces;
using PaperTrade.Infrastructure.Repositories;
using PaperTrade.Core.Services;
using System.Text.Json.Serialization;
var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Register services ----------

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IAssetRepository, EfAssetRepository>();
builder.Services.AddScoped<IPortfolioRepository, EfPortfolioRepository>();
builder.Services.AddScoped<ITradeRepository, EfTradeRepository>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<EfPriceRepository>();
builder.Services.AddScoped<IPriceRepository>(sp =>
    new CachedPriceRepository(
        sp.GetRequiredService<EfPriceRepository>(),
        sp.GetRequiredService<IMemoryCache>()));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
// Services (business rules)
builder.Services.AddScoped<AssetService>();
builder.Services.AddScoped<PortfolioService>();
builder.Services.AddScoped<TradingService>();
// Swagger UI (page at /swagger to test endpoints in the browser)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedPricesAsync(db);
}

// ---------- 2. Request pipeline ----------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();