# Stage 1: Build Image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY *.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o out

# Stage 2: Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Expose port 8080 (ASP.NET Core 8 default)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build-env /app/out .
ENTRYPOINT ["dotnet", "StudentPortal.dll"]
