# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj y restaurar primero (cache)
COPY OpenLibrary.Api/OpenLibrary.Api.csproj OpenLibrary.Api/
COPY OpenLibrary.Application/OpenLibrary.Application.csproj OpenLibrary.Application/
COPY OpenLibrary.Domain/OpenLibrary.Domain.csproj OpenLibrary.Domain/
COPY OpenLibrary.Infrastructure/OpenLibrary.Infrastructure.csproj OpenLibrary.Infrastructure/

RUN dotnet restore OpenLibrary.Api/OpenLibrary.Api.csproj

# Copiar todo y publicar
COPY . .
RUN dotnet publish OpenLibrary.Api/OpenLibrary.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# ASPNET escucha en 8080 dentro del contenedor
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OpenLibrary.Api.dll"]
