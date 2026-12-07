FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props BloomLog.slnx ./
COPY src/BloomLog.Web/BloomLog.Web.csproj src/BloomLog.Web/packages.lock.json ./src/BloomLog.Web/
RUN dotnet restore src/BloomLog.Web/BloomLog.Web.csproj

COPY . .
RUN dotnet publish src/BloomLog.Web/BloomLog.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
USER app
COPY --from=build --chown=app:app /app/publish .
COPY --from=build --chown=app:app /src/src/BloomLog.Web/certs/supabase-prod-ca-2021.crt /app/certs/supabase-prod-ca-2021.crt
ENTRYPOINT ["sh", "-c", "exec dotnet BloomLog.Web.dll --urls http://0.0.0.0:${PORT:-10000}"]
