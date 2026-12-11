# Bygg
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Kopiera projektfiler först för lager-cache på restore
COPY Plejd.slnx ./
COPY Plejd.Domain/*.csproj Plejd.Domain/
COPY Plejd.Infrastructure/*.csproj Plejd.Infrastructure/
COPY Plejd.Api/*.csproj Plejd.Api/
RUN dotnet restore Plejd.Api/Plejd.Api.csproj

COPY Plejd.Domain/ Plejd.Domain/
COPY Plejd.Infrastructure/ Plejd.Infrastructure/
COPY Plejd.Api/ Plejd.Api/
RUN dotnet publish Plejd.Api/Plejd.Api.csproj -c Release -o /app --no-restore

# Körning
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Plejd.Api.dll"]
