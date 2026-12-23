# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Only the project files first, so that the packages are restored again only when they change.
COPY src/Treasury.Domain/Treasury.Domain.csproj src/Treasury.Domain/
COPY src/Treasury.Application/Treasury.Application.csproj src/Treasury.Application/
COPY src/Treasury.Contracts/Treasury.Contracts.csproj src/Treasury.Contracts/
COPY src/Treasury.Infrastructure/Treasury.Infrastructure.csproj src/Treasury.Infrastructure/
COPY src/Treasury.Api/Treasury.Api.csproj src/Treasury.Api/
RUN dotnet restore src/Treasury.Api/Treasury.Api.csproj

COPY src/ src/
RUN dotnet publish src/Treasury.Api/Treasury.Api.csproj -c Release -o /app/publish --no-restore

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# The user without privileges that the .NET images bring.
USER $APP_UID

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Treasury.Api.dll"]
