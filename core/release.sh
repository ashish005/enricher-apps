#!/bin/bash
# Release build of every service (edu, rms, hms, tms, enricher) for an environment.
#
#   ./release.sh                 # production
#   ./release.sh qa|uat|production
#
# Publishes each service's Api and Worker in Release to Release/<env>/<Service>_Api and <Service>_Worker,
# and copies .env.<env> next to each. The apps take their settings from .env.<env> only (required at start-up).
# Run with ASPNETCORE_ENVIRONMENT (API) / DOTNET_ENVIRONMENT (Worker) = QA, UAT or Production.
set -euo pipefail

cd "$(dirname "$0")/.."
ENV_NAME="$(echo "${1:-production}" | tr '[:upper:]' '[:lower:]')"
case "$ENV_NAME" in
  qa) ENV_LABEL="QA" ;;
  uat) ENV_LABEL="UAT" ;;
  prod|production) ENV_NAME="production"; ENV_LABEL="Production" ;;
  *) echo "Unknown environment '$1'. Use qa, uat or production." >&2; exit 1 ;;
esac
ENV_FILE=".env.${ENV_NAME}"
OUT="Release/${ENV_NAME}"

[ -f "$ENV_FILE" ] || { echo "Missing $ENV_FILE. Copy .env.example to $ENV_FILE." >&2; exit 1; }
grep -q "CHANGE_ME" "$ENV_FILE" && { echo "$ENV_FILE still has CHANGE_ME values." >&2; exit 1; }

SERVICES_DIR="src/apps"
for SVC_DIR in "$SERVICES_DIR"/*/; do
  SVC_DIR="${SVC_DIR%/}"
  SVC_NAME="$(basename "$SVC_DIR")"
  echo "=== Building service: $SVC_NAME ==="
  for APP in Api Worker; do
    # Project file is <svc><App>.csproj (edu.Api.csproj) or Enricher<App>.csproj (enricher)
    CSPROJ=""
    if [ -f "$SVC_DIR/${SVC_NAME}.${APP}/${SVC_NAME}.${APP}.csproj" ]; then
      CSPROJ="$SVC_DIR/${SVC_NAME}.${APP}/${SVC_NAME}.${APP}.csproj"; APP_LABEL="${SVC_NAME}_${APP}"
    else
      echo "  (no ${APP} project for $SVC_NAME, skipping)"
      continue
    fi
    echo "Publishing ${APP_LABEL} (${ENV_NAME})..."
    dotnet publish "$CSPROJ" -c Release -o "${OUT}/${APP_LABEL}" -nologo -v q
    cp "$ENV_FILE" "${OUT}/${APP_LABEL}/${ENV_FILE}"
    chmod 600 "${OUT}/${APP_LABEL}/${ENV_FILE}"
  done
done

echo "Done: Release/${ENV_NAME}/${SVC_NAME}_Api and ${SVC_NAME}_Worker"
echo "Start an API:    cd Release/${ENV_NAME}/${SVC_NAME}_Api && ASPNETCORE_ENVIRONMENT=${ENV_LABEL} dotnet ${SVC_NAME}.Api.dll"
echo "Start a Worker:  cd Release/${ENV_NAME}/${SVC_NAME}_Worker && DOTNET_ENVIRONMENT=${ENV_LABEL} dotnet ${SVC_NAME}.Worker.dll"
