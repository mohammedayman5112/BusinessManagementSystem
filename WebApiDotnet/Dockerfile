FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["WebApiDotnet/WebApiDotnet.csproj", "WebApiDotnet/"]
RUN dotnet restore "WebApiDotnet/WebApiDotnet.csproj"
COPY . .
WORKDIR "/src/WebApiDotnet"
RUN dotnet publish "WebApiDotnet.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WebApiDotnet.dll"]
