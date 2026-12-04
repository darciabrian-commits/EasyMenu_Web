FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY EasyMenu.Web.csproj ./
RUN dotnet restore EasyMenu.Web.csproj

COPY . .
RUN dotnet publish EasyMenu.Web.csproj \
    -c Release \
    --no-restore \
    -o /app/publish \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "EasyMenu.Web.dll"]
