FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TestMongo/TestMongo.csproj", "TestMongo/"]
COPY ["ReviewPortalApi/ReviewPortalApi.csproj", "ReviewPortalApi/"]
RUN dotnet restore "./TestMongo/TestMongo.csproj"
COPY . .
WORKDIR "/src/TestMongo"
RUN dotnet build "./TestMongo.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TestMongo.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TestMongo.dll"]
