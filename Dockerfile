FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/PaperTrade.Api/PaperTrade.Api.csproj src/PaperTrade.Api/
COPY src/PaperTrade.Core/PaperTrade.Core.csproj src/PaperTrade.Core/
COPY src/PaperTrade.Infrastructure/PaperTrade.Infrastructure.csproj src/PaperTrade.Infrastructure/
RUN dotnet restore src/PaperTrade.Api/PaperTrade.Api.csproj

COPY src/ src/
RUN dotnet publish src/PaperTrade.Api/PaperTrade.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "PaperTrade.Api.dll"]