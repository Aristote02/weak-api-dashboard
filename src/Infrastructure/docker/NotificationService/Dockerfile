# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Shared/Contracts/Shared.Contracts.csproj src/Shared/Contracts/
COPY src/Services/NotificationService/NotificationService.BusinessLogic/NotificationService.BusinessLogic.csproj src/Services/NotificationService/NotificationService.BusinessLogic/
COPY src/Services/NotificationService/NotificationService.Api/NotificationService.Api.csproj src/Services/NotificationService/NotificationService.Api/
RUN dotnet restore src/Services/NotificationService/NotificationService.Api/NotificationService.Api.csproj

COPY src/Shared/Contracts/ src/Shared/Contracts/
COPY src/Services/NotificationService/ src/Services/NotificationService/
RUN dotnet publish src/Services/NotificationService/NotificationService.Api/NotificationService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "NotificationService.Api.dll"]
