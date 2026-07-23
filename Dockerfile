# Use the .NET SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy the solution and project files
COPY ./*.sln .
COPY /VertexERP.Domain/*.csproj ./VertexERP.Domain/
COPY /VertexERP.Common/*.csproj ./VertexERP.Common/
COPY /VertexERP.Service/*.csproj ./VertexERP.Service/
COPY /VertexERP.API/*.csproj ./VertexERP.API/

# Restore dependencies
RUN dotnet restore ./VertexERP.Domain/
RUN dotnet restore ./VertexERP.Common/
RUN dotnet restore ./VertexERP.Service/
RUN dotnet restore ./VertexERP.API/

# Copy the entire source code
COPY . .

# Publish the application
WORKDIR /app/VertexERP.API
RUN dotnet publish -c Release -o out

# Use the ASP.NET runtime image to run the application
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the published output from the build stage
COPY --from=build /app/VertexERP.API/out ./

# Copy the wwwroot and HtmlTemplates folders from the source
COPY --from=build /app/VertexERP.API/wwwroot ./wwwroot
COPY --from=build /app/VertexERP.API/HtmlTemplate ./HtmlTemplate

# Set the environment variable for ASP.NET Core URLs
ENV ASPNETCORE_URLS=http://*:7200

# Expose the necessary port
EXPOSE 7200

# Set the entry point for the application
ENTRYPOINT ["dotnet", "VertexERP.API.dll"]