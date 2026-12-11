# enricher-ai-extension
extension to ai capabilities

{
  "AWS": {
    "Region": "us-east-1",
    "S3Bucket": "my-dev-ocr-bucket",
    "TextractNotificationTopicArn": "arn:aws:sns:us-east-1:123456789012:AmazonTextract-enterprise-ocr-dev",
    "TextractServiceRoleArn": "arn:aws:iam::123456789012:role/enterprise-ocr-dev-textract",
    "SqsQueueUrl": "https://sqs.us-east-1.amazonaws.com/123456789012/enterprise-ocr-dev-ocr"
  },
  "ConnectionStrings": {
    "DatabaseType": "Postgres", 
    "DefaultConnection": "Host=localhost;Port=5432;Username=postgres;Password=password;Database=ocr"
  }
}

## Settings per environment (.env) and release builds

- **One file per environment:** every environment (Development, QA, UAT, Production) takes its settings from
  `.env.development`, `.env.qa`, `.env.uat` or `.env.production`.
  - The file is required; the app does not start without it.
  - There is no `appsettings.<Env>.json`. `appsettings.json` only supplies shared defaults.
  - Copy `.env.example` to the solution folder to create it. These files are git-ignored.
- **Where the apps look:** next to the app (published builds), then up to the solution folder (`dotnet run`, the IDE).
- **The file always wins:** it overrides every other source, in every environment, for both the API and the Worker.
  - That covers `appsettings.json`, user secrets, environment variables (including those `launchSettings.json` or the
    IDE set, such as `ASPNETCORE_URLS`) and command-line arguments.
  - Only `ASPNETCORE_ENVIRONMENT`/`DOTNET_ENVIRONMENT`, which choose the file, must be set outside it.
- **Reload on change:** the file is watched, and saving it reloads the configuration.
  - Values read through `IConfiguration`, `IOptionsMonitor` or `IOptionsSnapshot` (for example payments) apply
    immediately.
  - Values read once at startup need a restart: the database connection, the identity server/JWT authority, and
    `IOptions` settings.
  - In containers with mounted files, set `DOTNET_USE_POLLING_FILE_WATCHER=true`.
- **Picking the environment:** set `ASPNETCORE_ENVIRONMENT` for the API and `DOTNET_ENVIRONMENT` for the Worker to
  `Development`, `QA`, `UAT` or `Production`. When unset, the environment is Production; any other name is refused.
- **Key format:** keys use the environment-variable form, for example `ConnectionStrings__DefaultConnection`.
  `Cors__Origins` (comma-separated) replaces the CORS list.
- **Release build:** run `./release.sh`, `./release.sh production`, `./release.sh uat` or `./release.sh qa`. It publishes
  both apps to `Release/<env>/` and copies `.env.<env>` next to them. It refuses to build while the file is missing or
  still contains `CHANGE_ME`.
- **Docker:** `.dockerignore` keeps `.env*` out of images. Mount the file next to the app (the local compose mounts
  `.env.development`) or pass it with `--env-file`.

## Database migrations

Run these from the solution folder:
- `./db-migration.sh <name>` creates a migration and its SQL script.
- `./db-apply.sh --env <env>` applies the pending scripts.
- `./db-rollback.sh last --env <env>` rolls back the latest migration.

They take the connection string from `.env.<env>` (development, qa, uat or production). See
`Enricher.Migrations/readme.md`.
