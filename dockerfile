FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
#EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Jeśli projekt Server buduje też klienta React (SPA), zostaw instalację Node.js:
RUN curl -fsSL https://deb.nodesource.com/setup_22.x | bash -
RUN apt-get install -y nodejs

# Kopiowanie pliku projektu Server
COPY ["ExcuseMe.Server/ExcuseMe.Server.csproj", "ExcuseMe.Server/"]

# Jeśli masz osobny projekt klienta (np. excuseme.client), odkomentuj i dopasuj nazwy:
# COPY ["excuseme.client/excuseme.client.esproj", "excuseme.client/"]
# COPY ["excuseme.client/package.json", "excuseme.client/"]
# COPY ["excuseme.client/package-lock.json", "excuseme.client/"]

# Restore zależności NuGet dla Server
RUN dotnet restore "ExcuseMe.Server/ExcuseMe.Server.csproj"

# Kopiowanie całego kodu solucji
COPY . .

# Jeśli masz folder klienta i chcesz osobno zainstalować pakiety npm, odkomentuj:
# WORKDIR "/src/excuseme.client"
# RUN npm install

# Build projektu Server
WORKDIR "/src/ExcuseMe.Server"
RUN dotnet build "ExcuseMe.Server.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/ExcuseMe.Server"
RUN dotnet publish "ExcuseMe.Server.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ExcuseMe.Server.dll"]