# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Shared/Contracts/Shared.Contracts.csproj src/Shared/Contracts/
COPY src/Services/DataIngestor/DataIngestor.Domain/DataIngestor.Domain.csproj src/Services/DataIngestor/DataIngestor.Domain/
COPY src/Services/DataIngestor/DataIngestor.Application/DataIngestor.Application.csproj src/Services/DataIngestor/DataIngestor.Application/
COPY src/Services/DataIngestor/DataIngestor.Infrastructure/DataIngestor.Infrastructure.csproj src/Services/DataIngestor/DataIngestor.Infrastructure/
COPY src/Services/DataIngestor/DataIngestor.Api/DataIngestor.Api.csproj src/Services/DataIngestor/DataIngestor.Api/
RUN dotnet restore src/Services/DataIngestor/DataIngestor.Api/DataIngestor.Api.csproj

COPY src/Shared/Contracts/ src/Shared/Contracts/
COPY src/Services/DataIngestor/ src/Services/DataIngestor/
RUN dotnet publish src/Services/DataIngestor/DataIngestor.Api/DataIngestor.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DataIngestor.Api.dll"]
