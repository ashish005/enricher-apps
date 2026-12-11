# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/tms/tms.Core/tms.Core.csproj", "src/apps/tms/tms.Core/"]
COPY ["src/apps/tms/tms.BAL/tms.BAL.csproj", "src/apps/tms/tms.BAL/"]
COPY ["src/apps/tms/tms.Worker/tms.Worker.csproj", "src/apps/tms/tms.Worker/"]
RUN dotnet restore "src/apps/tms/tms.Worker/tms.Worker.csproj"
COPY . .
WORKDIR "/src/src/apps/tms/tms.Worker"
RUN dotnet publish "tms.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV DOTNET_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "tms.Worker.dll"]
