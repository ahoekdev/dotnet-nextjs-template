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

1. `just services up`: start Postgres and Mailpit, and wait until they're ready
2. `just api install`: restore packages and the `dotnet-ef` tool
3. `just api migrate`: apply migrations
4. `just api run`

After changing the model, add a migration with `just api migration NAME`, then apply it with `just api migrate`.

`just services down` stops Postgres and Mailpit and keeps the data. `just services reset` deletes the data; run `just services up` and `just api migrate` afterwards to start fresh.

## Production

On Railway, the `api` service connects to a Railway Postgres service through `ConnectionStrings__Default`, built from the `Postgres` service's `PG*` variables over the private network. The Docker image includes an EF Core migration bundle (`/app/efbundle`), which the `api` service's pre-deploy command runs before each deploy. If a migration fails, the deploy stops and the previous version keeps running.
