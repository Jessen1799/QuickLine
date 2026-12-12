FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["QuickLine.API/QuickLine.API.csproj", "QuickLine.API/"]
COPY ["QuickLine.Application/QuickLine.Application.csproj", "QuickLine.Application/"]
COPY ["QuickLine.Domain/QuickLine.Domain.csproj", "QuickLine.Domain/"]
COPY ["QuickLine.Infrastructure/QuickLine.Infrastructure.csproj", "QuickLine.Infrastructure/"]

RUN dotnet restore "QuickLine.API/QuickLine.API.csproj"

COPY . .
WORKDIR "/src/QuickLine.API"
RUN dotnet build "./QuickLine.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./QuickLine.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QuickLine.API.dll"]
