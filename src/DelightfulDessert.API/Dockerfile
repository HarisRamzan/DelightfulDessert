FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/DelightfulDessert.API/DelightfulDessert.API.csproj", "src/DelightfulDessert.API/"]
COPY ["src/DelightfulDessert.Application/DelightfulDessert.Application.csproj", "src/DelightfulDessert.Application/"]
COPY ["src/DelightfulDessert.Domain/DelightfulDessert.Domain.csproj", "src/DelightfulDessert.Domain/"]
COPY ["src/DelightfulDessert.Infrastructure/DelightfulDessert.Infrastructure.csproj", "src/DelightfulDessert.Infrastructure/"]
RUN dotnet restore "src/DelightfulDessert.API/DelightfulDessert.API.csproj"
COPY . .
WORKDIR "/src/src/DelightfulDessert.API"
RUN dotnet build "DelightfulDessert.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DelightfulDessert.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DelightfulDessert.API.dll"]
