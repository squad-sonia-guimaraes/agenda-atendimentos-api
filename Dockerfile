# Etapa 1: Compilação e publicação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copia o projeto para restaurar dependências
COPY AgendaAtendimentos/AgendaAtendimentos.csproj AgendaAtendimentos/

RUN dotnet restore AgendaAtendimentos/AgendaAtendimentos.csproj

# Copia o código da aplicação
COPY AgendaAtendimentos/ AgendaAtendimentos/

# Publica a API em Release
RUN dotnet publish AgendaAtendimentos/AgendaAtendimentos.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Etapa 2: Execução
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Configuração do ambiente
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:10000

EXPOSE 10000

# Copia somente os arquivos publicados
COPY --from=build /app/publish .

# Executa com usuário não privilegiado
USER $APP_UID

ENTRYPOINT ["dotnet", "AgendaAtendimentos.dll"]