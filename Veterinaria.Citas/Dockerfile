# Veterinaria.Citas. Contexto de build: carpeta Veterinaria.Citas.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Veterinaria.Citas.csproj .
RUN dotnet restore Veterinaria.Citas.csproj
COPY . .
RUN dotnet publish Veterinaria.Citas.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Render envia el trafico al puerto 10000 por defecto
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "Veterinaria.Citas.dll"]
