#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app

EXPOSE 6104
EXPOSE 6004

EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Services/Network/Network.API/Network.API.csproj", "src/Services/Network/Network.API/"]
# COPY ["src/Services/Network/Network.Infrastructure/Network.Infrastructure.csproj", "src/Services/Network/Network.Infrastructure/"]
# COPY ["src/BuildingBlocks/EventBus/EventBusRabbitMQ/EventBusRabbitMQ.csproj", "src/BuildingBlocks/EventBus/EventBusRabbitMQ/"]
# COPY ["src/BuildingBlocks/EventBus/EventBus/EventBus.csproj", "src/BuildingBlocks/EventBus/EventBus/"]
# COPY ["src/Shared/Promentum.SignalR/Promentum.SignalR.csproj", "src/Shared/Promentum.SignalR/"]
# COPY ["src/Services/Network/Network.Application/Network.Application.csproj", "src/Services/Network/Network.Application/"]
# COPY ["src/Shared/Promentum.Shared/Promentum.Shared.csproj", "src/Shared/Promentum.Shared/"]
# COPY ["src/Services/Network/Network.Persistence/Network.Persistence.csproj", "src/Services/Network/Network.Persistence/"]
# COPY ["src/BuildingBlocks/EventBus/IntegrationEventLogEF/IntegrationEventLogEF/IntegrationEventLogEF.csproj", "src/BuildingBlocks/EventBus/IntegrationEventLogEF/IntegrationEventLogEF/"]
# COPY ["src/Services/Network/Network.Domain/Network.Domain.csproj", "src/Services/Network/Network.Domain/"]
RUN dotnet restore "./src/Services/Network/Network.API/Network.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Network/Network.API"
RUN dotnet build "./Network.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Network.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Network.API.dll"]