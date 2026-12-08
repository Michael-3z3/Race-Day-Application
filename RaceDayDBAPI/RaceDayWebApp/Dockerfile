FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["RaceDayWebApp/RaceDayWebApp.csproj", "RaceDayWebApp/"]

RUN dotnet restore RaceDayWebApp/RaceDayWebApp.csproj

COPY . .

RUN dotnet publish RaceDayWebApp/RaceDayWebApp.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

ARG APP_UID=1654

RUN mkdir -p /keys && chown -R $APP_UID:$APP_UID /keys

USER $APP_UID

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "RaceDayWebApp.dll"]