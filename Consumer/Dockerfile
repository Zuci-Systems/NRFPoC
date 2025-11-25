# Use the official Microsoft .NET SDK image as base image
FROM mcr.microsoft.com/dotnet/runtime:8.0-alpine AS base
WORKDIR /
# Make sure we run the latest updates for this image
RUN apk update
RUN apk upgrade

# Build the project using the .NET CLI (Command Line Interface)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Consumer.csproj", "./"]
RUN dotnet restore "Consumer.csproj"
# Copy the source code and build it
COPY . .
RUN dotnet build -c Release -o /app

# Use the official Microsoft .NET SDK image as base image
FROM base AS final
WORKDIR /app
# Copy only the build output from 'build' stage to keep image small
COPY --from=build /app .

# Add this line before the entry point line in the .net core 8 docker file to run it as a non-root user
# Warning, the permissions of a non-root user are restricted. In newer Linux distributions ports lower than 1024 are blocked. So for a web application a higher port number will need to get used.
USER $APP_UID

# Set what to start 
ENTRYPOINT ["dotnet", "Consumer.dll"]