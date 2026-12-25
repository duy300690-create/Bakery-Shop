# Stage 1: Build voi .NET 10.0 LTS SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BakeryShop.Web/BakeryShop.Web.csproj BakeryShop.Web/
RUN dotnet restore BakeryShop.Web/BakeryShop.Web.csproj

COPY . .
WORKDIR /src/BakeryShop.Web
RUN dotnet publish BakeryShop.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime nhe cho Render
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BakeryShop.Web.dll"]
