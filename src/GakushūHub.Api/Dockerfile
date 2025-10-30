FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG CONFIGURATION=Release
WORKDIR /src

# Copy csproj files and restore first to leverage Docker layer caching
COPY ["src/GakushūHub.Api/GakushūHub.Api.csproj", "src/GakushūHub.Api/"]
COPY ["src/GakushūHub.Application/GakushūHub.Application.csproj", "src/GakushūHub.Application/"]
COPY ["src/GakushūHub.Domain/GakushūHub.Domain.csproj", "src/GakushūHub.Domain/"]
COPY ["src/GakushūHub.Infrastructure/GakushūHub.Infrastructure.csproj", "src/GakushūHub.Infrastructure/"]

RUN dotnet restore "src/GakushūHub.Api/GakushūHub.Api.csproj"

# Copy the rest of the sources and publish the app
COPY . .
WORKDIR /src/src/GakushūHub.Api
RUN dotnet publish "GakushūHub.Api.csproj" -c ${CONFIGURATION} -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create a non-root user for improved security
RUN addgroup --system app && adduser --system --ingroup app app || true

# Expose ports
ENV ASPNETCORE_URLS="http://+:80"
EXPOSE 80
EXPOSE 443

# Metadata useful for CI/CD
LABEL org.opencontainers.image.title="GakushūHub.Api"
LABEL org.opencontainers.image.description="GakushūHub ASP.NET Core Web API"
LABEL org.opencontainers.image.version="1.0.0"

COPY --from=build /app/publish ./
RUN chown -R app:app /app || true
USER app

ENTRYPOINT ["dotnet", "GakushūHub.Api.dll"]
