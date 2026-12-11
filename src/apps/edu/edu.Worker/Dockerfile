# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/edu/edu.Core/edu.Core.csproj", "src/apps/edu/edu.Core/"]
COPY ["src/apps/edu/edu.BAL/edu.BAL.csproj", "src/apps/edu/edu.BAL/"]
COPY ["src/apps/edu/edu.Worker/edu.Worker.csproj", "src/apps/edu/edu.Worker/"]
RUN dotnet restore "src/apps/edu/edu.Worker/edu.Worker.csproj"
COPY . .
WORKDIR "/src/src/apps/edu/edu.Worker"
RUN dotnet publish "edu.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV DOTNET_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "edu.Worker.dll"]
