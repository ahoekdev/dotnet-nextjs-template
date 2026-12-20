# Production database plan

Give the API on Railway a real Postgres database. Production already runs the database code, but has no connection string.

## Decisions

1. **Hosting**: a Railway Postgres service named `Postgres`, in the `dotnet-nextjs` project's `production` environment and region (europe-west4), with Railway's volume for its data.
2. **Connection**: on the `api` service, `ConnectionStrings__Default` = `Host=${{Postgres.PGHOST}};Port=${{Postgres.PGPORT}};Database=${{Postgres.PGDATABASE}};Username=${{Postgres.PGUSER}};Password=${{Postgres.PGPASSWORD}}`. Traffic stays on the private network, and the database gets no public port. No code changes.
3. **Migrations**: `api/Dockerfile` builds an EF Core migration bundle (`dotnet ef migrations bundle`) in the build stage and copies it into the runtime image. The `api` service's pre-deploy command runs it. If a migration fails, the deploy stops and the previous version keeps running. The API still doesn't migrate on startup.
4. **Where config lives**: the Railway settings (Postgres service, variable, pre-deploy command) are set on Railway itself, the way the existing services are set up. No `railway.json`.
5. **Rollout order**: the pre-deploy command is turned on only once an image containing the bundle is deployed. Otherwise that deploy would fail.
6. **Documentation**: a short "Production" note in the README's Database section.

## Approaches considered

- **Pre-deploy bundle (chosen)**: automatic, a failed migration blocks the deploy, and it keeps the no-migrate-on-startup rule.
- **Migrate on startup**: simplest, but reverses that rule and can misbehave with more than one replica.
- **Manual from a laptop**: easy to forget, and the database would need a public port.

## Left to the builder

- The exact bundle flags, and whether the bundle build needs `OpenApiGenerateDocumentsOnBuild=false` like the publish step does. Check these against the EF Core docs.
- The Postgres version. Matching the local `postgres:18` is preferred if Railway offers it.

## Out of scope

- Backups and restore drills
- A separate staging environment
- Health-check endpoints
