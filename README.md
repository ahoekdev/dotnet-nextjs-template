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

# Authentication

The API handles accounts with ASP.NET Core Identity, under `/api/auth` (`register`, `login`, `refresh`, `confirmEmail`, `forgotPassword`, `resetPassword`, `manage/info`). Signing in returns a bearer token that lasts 15 minutes and a refresh token that lasts 14 days. An email address must be confirmed before it can sign in. Passwords need at least 12 characters. See `docs/authentication-plan.md` for the full design.

## Locally

Emails go to Mailpit, which `just services up` starts: open its inbox at http://localhost:8025. Links in emails point at the web app (`Web:BaseUrl`, `http://localhost:3000`). In development the API always sends to Mailpit, so if it isn't running, registering fails with an SMTP connection error.

To try it in Scalar (`/scalar` while `just api run` is running): register, open the confirmation link's `userId` and `code` with `GET /api/auth/confirmEmail`, then log in and paste the `accessToken` into the authentication field.

## Production

Set these variables on the `api` service on Railway before deploying:

- `Web__BaseUrl`: the web app's public address, used in email links
- `Email__From`: the sender, for example `App <noreply@yourdomain.com>`, on a domain verified in Resend
- `Email__Resend__ApiKey`: the Resend API key. Railway blocks SMTP below the Pro plan, so every environment except development sends through Resend's HTTP API. The API refuses to start without this key and `Email__From`.
- `DataProtection__Certificate` and `DataProtection__CertificatePassword`: a base64-encoded PFX certificate and its password. They encrypt the keys stored in the `data_protection_keys` table, so a leaked database or backup can't be used to forge tokens. The API refuses to start in production without them.

To create a certificate:

```sh
openssl req -x509 -newkey rsa:4096 -sha256 -days 3650 -nodes -subj "/CN=api-data-protection" -keyout key.pem -out cert.pem
openssl pkcs12 -export -inkey key.pem -in cert.pem -out cert.pfx -passout pass:CHOOSE_A_PASSWORD
base64 -w0 cert.pfx
```

If you suspect the database leaked, delete the rows in `data_protection_keys`. That signs everyone out and invalidates links already sent.
