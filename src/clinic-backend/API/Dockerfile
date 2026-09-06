# Render: Root Directory = src/clinic-backend
# Dockerfile Path = API/Dockerfile
# Context phải là clinic-backend (không phải thư mục API) vì API.csproj reference
# Data, Dtos, Entities, Repositories, Services.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY API/API.csproj API/
COPY Data/Data.csproj Data/
COPY Dtos/Dtos.csproj Dtos/
COPY Entities/Entities.csproj Entities/
COPY Repositories/Repositories.csproj Repositories/
COPY Services/Services.csproj Services/

RUN dotnet restore API/API.csproj

COPY API/ API/
COPY Data/ Data/
COPY Dtos/ Dtos/
COPY Entities/ Entities/
COPY Repositories/ Repositories/
COPY Services/ Services/

RUN dotnet publish API/API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

EXPOSE 8080

COPY --from=build /app/publish .

# Render gán PORT lúc runtime; bind 0.0.0.0:$PORT (fallback 8080 khi chạy local).
ENTRYPOINT ["sh", "-c", "dotnet API.dll --urls http://0.0.0.0:${PORT:-8080}"]
