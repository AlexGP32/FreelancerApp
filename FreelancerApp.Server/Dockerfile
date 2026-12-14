# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY FreelancerApp.Server/FreelancerApp.Server.csproj FreelancerApp.Server/
RUN dotnet restore FreelancerApp.Server/FreelancerApp.Server.csproj
COPY FreelancerApp.Server/ FreelancerApp.Server/
RUN dotnet publish FreelancerApp.Server/FreelancerApp.Server.csproj -c Release -o /app/publish --no-restore

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FreelancerApp.Server.dll"]
