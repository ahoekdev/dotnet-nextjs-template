FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY Api/Api.csproj Api/
RUN dotnet restore Api/Api.csproj

COPY . ./
# The OpenAPI document is only needed by web/ during development, not in the image
RUN dotnet publish Api/Api.csproj -c Release -o /app/out --no-restore -p:OpenApiGenerateDocumentsOnBuild=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/out ./

ENTRYPOINT ["dotnet", "Api.dll"]
