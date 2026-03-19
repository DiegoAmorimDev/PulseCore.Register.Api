# Esta fase é usada para rodar a aplicação (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
# Opcional: EXPOSE 8081 se for usar HTTPS no container

# Esta fase é usada para compilar o projeto (SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copia o projeto respeitando a estrutura de pastas src/
COPY ["src/PulseCore.Registry.API/PulseCore.Registry.API.csproj", "src/PulseCore.Registry.API/"]

# Restaura as dependências
RUN dotnet restore "./src/PulseCore.Registry.API/PulseCore.Registry.API.csproj"

# Copia todo o resto do código
COPY src/ ./src/

# Define a pasta de trabalho para o build
WORKDIR "/src/src/PulseCore.Registry.API"
RUN dotnet build "./PulseCore.Registry.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase publica a aplicação
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PulseCore.Registry.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Estágio Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "PulseCore.Registry.API.dll"]