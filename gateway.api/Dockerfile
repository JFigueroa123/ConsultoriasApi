# Imagen base de runtime .NET 8
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Exponer el puerto por defecto
EXPOSE 8080

# Copiar los archivos publicados (usa Release para producción)
#COPY bin/Release/net8.0/publish/ .
COPY bin/Debug/net8.0/publish/ .

# Variables de entorno
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS=http://+:8080

# Punto de entrada
ENTRYPOINT ["dotnet", "Consultorias.Api.dll"]
