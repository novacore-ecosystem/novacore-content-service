# Build from the repository root:
#   docker build -f src/NovaCore.Content.DbMigrator/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Content.Application/NovaCore.Content.Application.csproj", "src/NovaCore.Content.Application/"]
COPY ["src/NovaCore.Content.Domain/NovaCore.Content.Domain.csproj", "src/NovaCore.Content.Domain/"]
COPY ["src/NovaCore.Content.Infrastructure/NovaCore.Content.Infrastructure.csproj", "src/NovaCore.Content.Infrastructure/"]
COPY ["src/NovaCore.Content.Persistence/NovaCore.Content.Persistence.csproj", "src/NovaCore.Content.Persistence/"]
COPY ["src/NovaCore.Content.DbMigrator/NovaCore.Content.DbMigrator.csproj", "src/NovaCore.Content.DbMigrator/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token     env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)"     dotnet restore "src/NovaCore.Content.DbMigrator/NovaCore.Content.DbMigrator.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Content.DbMigrator/NovaCore.Content.DbMigrator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "NovaCore.Content.DbMigrator.dll"]
