# Veterinaria.Api (microservicio 1). Contexto de build: raiz del repositorio (necesita los 4 proyectos).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Veterinaria.Entidades/Veterinaria.Entidades.csproj Veterinaria.Entidades/
COPY Veterinaria.Datos/Veterinaria.Datos.csproj Veterinaria.Datos/
COPY Veterinaria.Negocio/Veterinaria.Negocio.csproj Veterinaria.Negocio/
COPY Veterinaria.Api/Veterinaria.Api.csproj Veterinaria.Api/
RUN dotnet restore Veterinaria.Api/Veterinaria.Api.csproj
COPY Veterinaria.Entidades/ Veterinaria.Entidades/
COPY Veterinaria.Datos/ Veterinaria.Datos/
COPY Veterinaria.Negocio/ Veterinaria.Negocio/
COPY Veterinaria.Api/ Veterinaria.Api/
RUN dotnet publish Veterinaria.Api/Veterinaria.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Render envia el trafico al puerto 10000 por defecto
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "Veterinaria.Api.dll"]
