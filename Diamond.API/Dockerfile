
# Imagen de .NET 10 para compilar la API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiar el archivo del proyecto
COPY Diamond.API.csproj ./

# Restaurar los paquetes NuGet
RUN dotnet restore Diamond.API.csproj

# Copiar el codigo fuente
COPY . .

# Compilar y publicar la API
RUN dotnet publish Diamond.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Imagen para ejecutar ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Instalar dependencias de fuentes para QuestPDF
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
       fontconfig \
       fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

# Copiar la API compilada
COPY --from=build /app/publish .

# Configurar el entorno de produccion
ENV ASPNETCORE_ENVIRONMENT=Production

# Configurar el puerto
ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

# Ejecutar con un usuario sin privilegios de administrador
USER $APP_UID

# Iniciar Diamond.API
ENTRYPOINT ["dotnet", "Diamond.API.dll"]
