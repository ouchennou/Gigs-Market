FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY *.sln .
COPY GigsMarket.API/*.csproj ./GigsMarket.API/
COPY GigsMarket.Application/*.csproj ./GigsMarket.Application/
COPY GigsMarket.Domain/*.csproj ./GigsMarket.Domain/
COPY GigsMarket.Infrastructure/*.csproj ./GigsMarket.Infrastructure/

RUN dotnet restore

COPY . .

WORKDIR /src/GigsMarket.API
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "GigsMarket.API.dll"]