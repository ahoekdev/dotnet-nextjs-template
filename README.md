# Initialization

# API

## main project

dotnet new sln -n Api -o api
dotnet new webapi --use-controllers -o api/Api -n Api
dotnet new gitignore -o api
dotnet sln api add api/Api/Api.csproj

## test project

dotnet new xunit -o api/Api.Tests -n Api.Tests
dotnet add api/Api.Tests reference api/Api/Api.csproj
dotnet sln api add api/Api.Tests/Api.Tests.csproj

# WEB

npx create-next-app@latest web --yes --no-tailwind --use-npm --disable-git
