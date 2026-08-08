FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY NuGet.Config ./
COPY MoneyKeeper.slnx ./
COPY src/Backend/MoneyKeeper.Domain/MoneyKeeper.Domain.csproj src/Backend/MoneyKeeper.Domain/
COPY src/Backend/MoneyKeeper.Application/MoneyKeeper.Application.csproj src/Backend/MoneyKeeper.Application/
COPY src/Backend/MoneyKeeper.Infrastructure/MoneyKeeper.Infrastructure.csproj src/Backend/MoneyKeeper.Infrastructure/
COPY src/Backend/MoneyKeeper.Api/MoneyKeeper.Api.csproj src/Backend/MoneyKeeper.Api/
RUN dotnet restore MoneyKeeper.slnx --configfile NuGet.Config
COPY . .
RUN dotnet publish src/Backend/MoneyKeeper.Api/MoneyKeeper.Api.csproj -c Release -o /app/publish --no-restore

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MoneyKeeper.Api.dll"]
