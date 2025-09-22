# Use the official .NET 9 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY TodsApi.WebApi/TodsApi.WebApi.csproj TodsApi.WebApi/
RUN dotnet restore TodsApi.WebApi/TodsApi.WebApi.csproj

# Copy the entire source code
COPY . .
WORKDIR /src/TodsApi.WebApi

# Build the application
RUN dotnet build TodsApi.WebApi.csproj -c Release -o /app/build

# Publish the application
RUN dotnet publish TodsApi.WebApi.csproj -c Release -o /app/publish

# Use the official .NET 9 runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Expose the port
EXPOSE 5001
EXPOSE 5000

# Set the entry point
ENTRYPOINT ["dotnet", "TodsApi.WebApi.dll"]