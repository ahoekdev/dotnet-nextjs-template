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

# Database

Items are stored in Postgres, which runs locally in Docker (`compose.yaml`).

First run:

1. `just db up`: start Postgres and wait until it's ready
2. `just api install`: restore packages and the `dotnet-ef` tool
3. `just api migrate`: apply migrations
4. `just api run`

After changing the model, add a migration with `just api migration NAME`, then apply it with `just api migrate`.

`just db down` stops Postgres and keeps the data. `just db reset` deletes the data; run `just db up` and `just api migrate` afterwards to start fresh.
