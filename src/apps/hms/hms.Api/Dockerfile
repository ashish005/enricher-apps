# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.App/Shared.App.csproj", "src/shared/Shared.App/"]
COPY ["src/shared/Shared.BAL/Shared.BAL.csproj", "src/shared/Shared.BAL/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/hms/hms.Core/hms.Core.csproj", "src/apps/hms/hms.Core/"]
COPY ["src/apps/hms/hms.BAL/hms.BAL.csproj", "src/apps/hms/hms.BAL/"]
COPY ["src/apps/hms/hms.Api/hms.Api.csproj", "src/apps/hms/hms.Api/"]
RUN dotnet restore "src/apps/hms/hms.Api/hms.Api.csproj"
COPY . .
WORKDIR "/src/src/apps/hms/hms.Api"
RUN dotnet publish "hms.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "hms.Api.dll"]
