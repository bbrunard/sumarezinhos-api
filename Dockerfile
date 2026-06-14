# ── Estágio 1: Build ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia os .csproj e restaura dependências (aproveitando cache do Docker)
COPY ["AdocaoAnimais.API/AdocaoAnimais.API.csproj",             "AdocaoAnimais.API/"]
COPY ["AdocaoAnimais.Application/AdocaoAnimais.Application.csproj", "AdocaoAnimais.Application/"]
COPY ["AdocaoAnimais.Domain/AdocaoAnimais.Domain.csproj",       "AdocaoAnimais.Domain/"]
COPY ["AdocaoAnimais.Infrastructure/AdocaoAnimais.Infrastructure.csproj", "AdocaoAnimais.Infrastructure/"]

RUN dotnet restore "AdocaoAnimais.API/AdocaoAnimais.API.csproj"

# Copia o restante e publica em modo Release
COPY . .
WORKDIR /src/AdocaoAnimais.API
RUN dotnet publish "AdocaoAnimais.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Estágio 2: Runtime ────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Porta padrão que o Render espera
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "AdocaoAnimais.API.dll"]