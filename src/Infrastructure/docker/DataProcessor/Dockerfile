# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Shared/Contracts/Shared.Contracts.csproj src/Shared/Contracts/
COPY src/Services/DataProcessor/DataProcessor.Domain/DataProcessor.Domain.csproj src/Services/DataProcessor/DataProcessor.Domain/
COPY src/Services/DataProcessor/DataProcessor.Application/DataProcessor.Application.csproj src/Services/DataProcessor/DataProcessor.Application/
COPY src/Services/DataProcessor/DataProcessor.Infrastructure/DataProcessor.Infrastructure.csproj src/Services/DataProcessor/DataProcessor.Infrastructure/
COPY src/Services/DataProcessor/DataProcessor.Api/DataProcessor.Api.csproj src/Services/DataProcessor/DataProcessor.Api/
RUN dotnet restore src/Services/DataProcessor/DataProcessor.Api/DataProcessor.Api.csproj

COPY src/Shared/Contracts/ src/Shared/Contracts/
COPY src/Services/DataProcessor/ src/Services/DataProcessor/
RUN dotnet publish src/Services/DataProcessor/DataProcessor.Api/DataProcessor.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DataProcessor.Api.dll"]
