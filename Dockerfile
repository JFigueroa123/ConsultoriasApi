# Usar solo la imagen de runtime (no necesitamos SDK)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Puerto estándar para contenedores de .NET 8
EXPOSE 8080

# Copiar los archivos ya publicados
COPY bin/Debug/net8.0/publish/ .

# Punto de entrada de la aplicación
ENTRYPOINT ["dotnet", "Consultorias.Api.dll"]