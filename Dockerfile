FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish LocalApiNet.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8455
EXPOSE 8455
RUN mkdir data && chown $APP_UID data
USER $APP_UID
ENTRYPOINT ["dotnet", "LocalApiNet.dll"]