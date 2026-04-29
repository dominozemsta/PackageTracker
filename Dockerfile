
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src


COPY ["PackageTracker.Api/PackageTracker.Api.csproj", "PackageTracker.Api/"]
COPY ["PackageTracker.Core/PackageTracker.Core.csproj", "PackageTracker.Core/"]


RUN dotnet restore "PackageTracker.Api/PackageTracker.Api.csproj"


COPY . .
WORKDIR "/src/PackageTracker.Api"
RUN dotnet build "PackageTracker.Api.csproj" -c Release -o /app/build


FROM build AS publish
RUN dotnet publish "PackageTracker.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
COPY --from=publish /app/publish .


COPY PackageTracker.Core/Data/Scripts/package_tracker_api.yaml ./Data/

ENTRYPOINT ["dotnet", "PackageTracker.Api.dll"]