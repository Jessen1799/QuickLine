# Gets the lightweight .NET runtime image and names this stage "base"
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

# Run the container as a non-root user for security
USER $APP_UID

# Creates and sets the working directory inside the container to /app
WORKDIR /app

# Expose ports 8080 (HTTP) and 8081 (HTTPS)
EXPOSE 8080
EXPOSE 8081


# Gets the full .NET SDK image and names this stage "build"
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Build-time variable that defaults to "Release"
ARG BUILD_CONFIGURATION=Release

# Create and set the working directory to /src
WORKDIR /src

# Copy the .csproj files for each layer of the Clean Architecture into /src
COPY ["QuickLine.API/QuickLine.API.csproj", "QuickLine.API/"]
COPY ["QuickLine.Application/QuickLine.Application.csproj", "QuickLine.Application/"]
COPY ["QuickLine.Domain/QuickLine.Domain.csproj", "QuickLine.Domain/"]
COPY ["QuickLine.Infrastructure/QuickLine.Infrastructure.csproj", "QuickLine.Infrastructure/"]

# Download/restore NuGet dependencies for the API project and its referenced projects including the rest of CLEAN
RUN dotnet restore "QuickLine.API/QuickLine.API.csproj"

# Copy the source code from the Clean Architecture layers into /src
COPY . .

#Create and change to /QuickLine.API
WORKDIR "/src/QuickLine.API"

#Builds the entire project, using the full sdk, inside ./QuickLine.API.csproj using the 
#configuration BUILD_CONFIGURATION and put the compiled files in /app/build directory
RUN dotnet build "./QuickLine.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Create a new "publish" stage based on the "build" stage
FROM build AS publish

#Build-time variable that defualts to "Release" 
ARG BUILD_CONFIGURATION=Release

# Publish the application (with all required dependencies) to /app/publish without a native OS executable
RUN dotnet publish "./QuickLine.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Create final runtime stage based on the lightweight "base" image
FROM base AS final

# Change to /app directory
WORKDIR /app

# Copy the published application files from the "publish" stage into /app
COPY --from=publish /app/publish .

# Configure the container to run QuickLine.API.dll when it starts
ENTRYPOINT ["dotnet", "QuickLine.API.dll"]
