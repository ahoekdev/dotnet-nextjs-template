# List recipes
default:
    @just --list

# Run api and web together
[parallel]
dev: api web

# Run the API
[working-directory: 'api']
api:
    dotnet watch --project Api

# Run the Next.js dev server
[working-directory: 'web']
web:
    npm run dev

# Install dependencies
install:
    cd api && dotnet restore
    cd web && npm install

# Build both projects
build:
    cd api && dotnet build
    cd web && npm run build

# Format and auto-fix lint issues in web (prettier first, so it still runs if a linter finds unfixable errors)
[working-directory: 'web']
fix:
    npm run fix

# Run API tests
[working-directory: 'api']
test:
    dotnet test
