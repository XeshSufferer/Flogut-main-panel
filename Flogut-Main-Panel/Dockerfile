FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Flogut-Main-Panel/Flogut-Main-Panel.csproj", "Flogut-Main-Panel/"]
RUN dotnet restore "Flogut-Main-Panel/Flogut-Main-Panel.csproj"
COPY . .
WORKDIR "/src/Flogut-Main-Panel"
RUN dotnet build "./Flogut-Main-Panel.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Flogut-Main-Panel.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Flogut-Main-Panel.dll"]
