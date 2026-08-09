# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the Backend folder (since docker-compose context is root)
COPY Backend/src/API/API.csproj src/API/
COPY Backend/src/Application/Application.csproj src/Application/
COPY Backend/src/Domain/Domain.csproj src/Domain/
COPY Backend/src/Infrastructure/Infrastructure.csproj src/Infrastructure/

# Restore
RUN dotnet restore src/API/API.csproj

# Copy everything else
COPY Backend/ .

# Publish
WORKDIR /src/src/API
RUN dotnet publish API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "API.dll"]