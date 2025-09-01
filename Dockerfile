FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/SecureBankingApp.API/SecureBankingApp.API.csproj", "SecureBankingApp.API/"]
COPY ["src/SecureBankingApp.Core/SecureBankingApp.Core.csproj", "SecureBankingApp.Core/"]
COPY ["src/SecureBankingApp.Infrastructure/SecureBankingApp.Infrastructure.csproj", "SecureBankingApp.Infrastructure/"]
COPY ["src/SecureBankingApp.Services/SecureBankingApp.Services.csproj", "SecureBankingApp.Services/"]

RUN dotnet restore "SecureBankingApp.API/SecureBankingApp.API.csproj"
COPY src/. .
WORKDIR "/src/SecureBankingApp.API"
RUN dotnet build "SecureBankingApp.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SecureBankingApp.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SecureBankingApp.API.dll"]
