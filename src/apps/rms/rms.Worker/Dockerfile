# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/rms/rms.Core/rms.Core.csproj", "src/apps/rms/rms.Core/"]
COPY ["src/apps/rms/rms.BAL/rms.BAL.csproj", "src/apps/rms/rms.BAL/"]
COPY ["src/apps/rms/rms.Worker/rms.Worker.csproj", "src/apps/rms/rms.Worker/"]
RUN dotnet restore "src/apps/rms/rms.Worker/rms.Worker.csproj"
COPY . .
WORKDIR "/src/src/apps/rms/rms.Worker"
RUN dotnet publish "rms.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV DOTNET_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "rms.Worker.dll"]
