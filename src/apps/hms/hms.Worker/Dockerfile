# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/hms/hms.Core/hms.Core.csproj", "src/apps/hms/hms.Core/"]
COPY ["src/apps/hms/hms.BAL/hms.BAL.csproj", "src/apps/hms/hms.BAL/"]
COPY ["src/apps/hms/hms.Worker/hms.Worker.csproj", "src/apps/hms/hms.Worker/"]
RUN dotnet restore "src/apps/hms/hms.Worker/hms.Worker.csproj"
COPY . .
WORKDIR "/src/src/apps/hms/hms.Worker"
RUN dotnet publish "hms.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV DOTNET_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "hms.Worker.dll"]
