# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/Services/GraphQLGateway/GraphQLGateway.Domain/GraphQLGateway.Domain.csproj src/Services/GraphQLGateway/GraphQLGateway.Domain/
COPY src/Services/GraphQLGateway/GraphQLGateway.Application/GraphQLGateway.Application.csproj src/Services/GraphQLGateway/GraphQLGateway.Application/
COPY src/Services/GraphQLGateway/GraphQLGateway.Infrastructure/GraphQLGateway.Infrastructure.csproj src/Services/GraphQLGateway/GraphQLGateway.Infrastructure/
COPY src/Services/GraphQLGateway/GraphQLGateway.API/GraphQLGateway.API.csproj src/Services/GraphQLGateway/GraphQLGateway.API/
RUN dotnet restore src/Services/GraphQLGateway/GraphQLGateway.API/GraphQLGateway.API.csproj

COPY src/Services/GraphQLGateway/ src/Services/GraphQLGateway/
RUN dotnet publish src/Services/GraphQLGateway/GraphQLGateway.API/GraphQLGateway.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GraphQLGateway.API.dll"]
