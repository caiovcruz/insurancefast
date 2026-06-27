FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore "src/ContratacaoService/InsuranceFast.ContratacaoService.API/InsuranceFast.ContratacaoService.API.csproj"

RUN dotnet publish \
    "src/ContratacaoService/InsuranceFast.ContratacaoService.API/InsuranceFast.ContratacaoService.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "InsuranceFast.ContratacaoService.API.dll"]