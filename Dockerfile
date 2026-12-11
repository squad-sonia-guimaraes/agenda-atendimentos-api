FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY AgendaAtendimentos/AgendaAtendimentos.csproj AgendaAtendimentos/
RUN dotnet restore AgendaAtendimentos/AgendaAtendimentos.csproj

COPY AgendaAtendimentos/ AgendaAtendimentos/
RUN dotnet publish AgendaAtendimentos/AgendaAtendimentos.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 10000
ENTRYPOINT ["sh", "-c", "dotnet AgendaAtendimentos.dll --urls http://0.0.0.0:${PORT:-10000}"]