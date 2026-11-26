# GatewayApi. Contexto de build: carpeta GatewayApi.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY GatewayApi.csproj .
RUN dotnet restore GatewayApi.csproj
COPY . .
RUN dotnet publish GatewayApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Render envia el trafico al puerto 10000 por defecto
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "GatewayApi.dll"]
