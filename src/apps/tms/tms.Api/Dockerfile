# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["enricher-apps.sln", "./"]
COPY ["src/shared/Shared.Core/Shared.Core.csproj", "src/shared/Shared.Core/"]
COPY ["src/shared/Shared.App/Shared.App.csproj", "src/shared/Shared.App/"]
COPY ["src/shared/Shared.BAL/Shared.BAL.csproj", "src/shared/Shared.BAL/"]
COPY ["src/shared/Shared.Infra/Shared.Infra.csproj", "src/shared/Shared.Infra/"]
COPY ["src/apps/tms/tms.Core/tms.Core.csproj", "src/apps/tms/tms.Core/"]
COPY ["src/apps/tms/tms.BAL/tms.BAL.csproj", "src/apps/tms/tms.BAL/"]
COPY ["src/apps/tms/tms.Api/tms.Api.csproj", "src/apps/tms/tms.Api/"]
RUN dotnet restore "src/apps/tms/tms.Api/tms.Api.csproj"
COPY . .
WORKDIR "/src/src/apps/tms/tms.Api"
RUN dotnet publish "tms.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "tms.Api.dll"]
