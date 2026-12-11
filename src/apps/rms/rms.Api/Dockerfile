# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.App/Shared.App.csproj", "src/shared/Shared.App/"]
COPY ["src/shared/Shared.BAL/Shared.BAL.csproj", "src/shared/Shared.BAL/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/rms/rms.Core/rms.Core.csproj", "src/apps/rms/rms.Core/"]
COPY ["src/apps/rms/rms.BAL/rms.BAL.csproj", "src/apps/rms/rms.BAL/"]
COPY ["src/apps/rms/rms.Api/rms.Api.csproj", "src/apps/rms/rms.Api/"]
RUN dotnet restore "src/apps/rms/rms.Api/rms.Api.csproj"
COPY . .
WORKDIR "/src/src/apps/rms/rms.Api"
RUN dotnet publish "rms.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "rms.Api.dll"]
