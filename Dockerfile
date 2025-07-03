FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY publish/ .

EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "TestingGround.dll"]
