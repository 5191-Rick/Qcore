FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY QCore.sln .
COPY QCore.csproj .
COPY QCore.Application/QCore.csproj QCore.Application/
COPY QCore.QM.Clock/QCore.QM.Clock.csproj QCore.QM.Clock/
COPY QCore.QM.Common/QCore.QM.Common.csproj QCore.QM.Common/
COPY QCore.QM.DAL/QCore.QM.DAL.csproj QCore.QM.DAL/
COPY QCore.QM.Database/QCore.QM.Database.csproj QCore.QM.Database/
COPY QCore.QM.DTO/QCore.QM.DTO.csproj QCore.QM.DTO/
COPY QCore.QM.Mapper/QCore.QM.Mapper.csproj QCore.QM.Mapper/
COPY QCore.QM.UnitTests/QCore.QM.UnitTests.csproj QCore.QM.UnitTests/
COPY QCore/QCore.csproj QCore/

RUN dotnet restore QCore.Application/QCore.csproj

COPY . .

RUN dotnet publish QCore.Application/QCore.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "QCore.dll"]
