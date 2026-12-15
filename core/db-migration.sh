#!/bin/bash
# Creates an EF Core migration for a service and its SQL script.
#
#   ./db-migration.sh <service> <migration-name> [--env <env>]
#
# Example: ./db-migration.sh edu 1_0_1   ->   src/apps/edu/edu.Migrations/sql/postgres_1_0_1_Delta.sql
set -euo pipefail

if [ $# -lt 2 ]; then
  echo "Usage: $0 <service> <migration-name> [--env <env>]" >&2
  exit 1
fi

SERVICE="$1"
MIGRATION_NAME="$2"
ENV_NAME="$3"

shift 2

while [ $# -gt 0 ]; do
  case "$1" in
    --env) ENV_NAME="$2"; shift 2 ;;
    *) echo "Unknown option $1" >&2; exit 1 ;;
  esac
done
echo "Inittiate Migration for ${ENV_NAME}"

case "$MIGRATION_NAME" in
  *[!a-zA-Z0-9_-]*) echo "Invalid migration name: $MIGRATION_NAME" >&2; exit 1 ;;
esac

SVC_DIR="src/apps/$SERVICE"
if [ ! -d "$SVC_DIR" ]; then
  echo "Service '$SERVICE' not found under src/apps/." >&2
  exit 1
fi

MPROJ="$SVC_DIR/${SERVICE}.Migrations/${SERVICE}.Migrations.csproj"
DB_CONTEXT="AppDbContext"
if [ ! -f "$MPROJ" ]; then
  echo "No migrations project for $SERVICE." >&2
  exit 1
fi

command -v dotnet >/dev/null 2>&1 || { echo "dotnet CLI not found." >&2; exit 1; }
dotnet ef --version >/dev/null 2>&1 || { echo "dotnet-ef not found: dotnet tool install --global dotnet-ef --version 8.*" >&2; exit 1; }

SOLUTION_DIR="$(pwd)"
if [ -f "$SOLUTION_DIR/.env.${ENV_NAME}" ]; then
  CONN="$(grep -E '^[[:space:]]*(export[[:space:]]+)?ConnectionStrings(__|:)DefaultConnection[[:space:]]*=' "$SOLUTION_DIR/.env.${ENV_NAME}" | tail -n1 | sed -E 's/^[^=]*=[[:space:]]*//; s/[[:space:]]+$//; s/^"(.*)"$/\1/; s/^'"'"'(.*)'"'"'$/\1/')"
  [ -n "$CONN" ] && export ConnectionStrings__DefaultConnection="$CONN"
fi

MIG_DIR="$SVC_DIR/$(basename "$MPROJ" .csproj)"
SQL_OUT="$MIG_DIR/sql"
mkdir -p "$SQL_OUT"

if [ -n "$(find "$MIG_DIR/Migrations" -type f -name "*_${MIGRATION_NAME}.cs" 2>/dev/null | head -n1)" ]; then
  echo "Migration ${MIGRATION_NAME} already exists." >&2
  exit 1
fi

echo "Building $MPROJ..."
dotnet build "$MPROJ" -c Release -nologo -v q

echo "Creating migration ${MIGRATION_NAME}..."
dotnet ef migrations add "$MIGRATION_NAME" -p "$MPROJ" -c "$DB_CONTEXT" -o Migrations

MIGRATION_FILE="$(find "$MIG_DIR/Migrations" -type f -name "*_${MIGRATION_NAME}.cs" ! -name "*.Designer.cs" | head -n1)"
if [ ! -f "$MIGRATION_FILE" ]; then
  echo "The migration file was not created." >&2
  exit 1
fi

if ! grep -q "migrationBuilder\." "$MIGRATION_FILE"; then
  echo "The model has no changes; removing empty migration."
  dotnet ef migrations remove -p "$MPROJ" -c "$DB_CONTEXT" -f
  exit 0
fi

MIGRATIONS="$(dotnet ef migrations list -p "$MPROJ" -c "$DB_CONTEXT" --no-connect 2>/dev/null | tr -d '\r' | grep -E '^[0-9]{14}_' | sed 's/ (Pending)//' )"
CURRENT="$(echo "$MIGRATIONS" | grep "_${MIGRATION_NAME}$" | tail -n1)"
PREVIOUS="$(echo "$MIGRATIONS" | grep -B1 "^${CURRENT}$" | head -n1)"

if [ -z "$PREVIOUS" ] || [ "$PREVIOUS" = "$CURRENT" ]; then
  SCRIPT_FILE="$SQL_OUT/postgres_${MIGRATION_NAME}_Full.sql"
  echo "First migration: full script"
  dotnet ef migrations script 0 "$CURRENT" -p "$MPROJ" -c "$DB_CONTEXT" -o "$SCRIPT_FILE"
else
  SCRIPT_FILE="$SQL_OUT/postgres_${MIGRATION_NAME}_Delta.sql"
  echo "Delta script ${PREVIOUS} -> ${CURRENT}"
  dotnet ef migrations script "$PREVIOUS" "$CURRENT" -p "$MPROJ" -c "$DB_CONTEXT" -o "$SCRIPT_FILE"
fi

if [ ! -s "$SCRIPT_FILE" ]; then
  echo "The SQL script is empty; removing the migration." >&2
  dotnet ef migrations remove -p "$MPROJ" -c "$DB_CONTEXT" -f
  exit 1
fi

if grep -qi "DROP TABLE" "$SCRIPT_FILE"; then
  echo "The script contains DROP TABLE; review before applying."
fi
echo "Migration ${CURRENT} created."
echo "Script: $SCRIPT_FILE ($(wc -c < "$SCRIPT_FILE" | tr -d ' ') bytes)"
#exec "$(dirname "$0")/core/db-migration.sh" edu 1_0_1 --env production "$@"
echo "   Next:   sh db-apply.sh --dry-run --env ${ENV_NAME}   then  sh db-apply.sh --env ${ENV_NAME}"