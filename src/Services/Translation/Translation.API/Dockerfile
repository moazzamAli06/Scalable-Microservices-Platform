#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app

EXPOSE 6107
EXPOSE 6007

EXPOSE 80
EXPOSE 443
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Services/Translation/Translation.API/Translation.API.csproj", "src/Services/Translation/Translation.API/"]
RUN dotnet restore "src/Services/Translation/Translation.API/Translation.API.csproj"
COPY . .


# Add the file and ensure write permission
COPY "/src/src/Services/Translation/Translation.API/translations.json" /app/translations.json
RUN chmod 664 /app/translations.json

WORKDIR "/src/src/Services/Translation/Translation.API"
RUN dotnet build "./Translation.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Translation.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Translation.API.dll"]