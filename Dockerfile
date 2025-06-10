
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TestingGround/TestingGround.csproj TestingGround/
COPY TestingGround.Common/TestingGround.Common.csproj TestingGround.Common/
COPY TestingGround.Database/TestingGround.Database.csproj TestingGround.Database/
COPY TestingGrounds.DAL/TestingGrounds.DAL.csproj TestingGrounds.DAL/
COPY QCore/QCore.csproj QCore/


RUN dotnet restore TestingGround/TestingGround.csproj
COPY . .

WORKDIR /src/TestingGround
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "TestingGround.dll"]
