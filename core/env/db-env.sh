#!/bin/bash
# Shared by the solution-level database scripts (db-apply.sh, db-migration.sh, db-rollback.sh); source it, don't run it.
#
# The connection comes from the solution's .env file of the chosen environment (the same file the API and Worker read):
#   --env development | qa | uat | production   →   <solution>/.env.<env>   (default: development)
#   --config <file>                              →   any .env file (or appsettings*.json)
#   --connection "<Npgsql connection string>"
# db_resolve_connection exports ConnectionStrings__DefaultConnection (read by Enricher.Migrations'
# DesignTimeDbContextFactory for dotnet ef) and the libpq PG* variables (for psql / pg_dump), so the password
# never appears on a command line.

SOLUTION_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
MIGRATIONS_DIR="$SOLUTION_DIR/Enricher.Migrations"
MIGRATION_PROJECT="$MIGRATIONS_DIR/Enricher.Migrations.csproj"
DB_CONTEXT="AppDbContext"

die() { echo "❌ $*" >&2; exit 1; }
CALLER_DIR="${CALLER_DIR:-$(pwd)}"
# A path given on the command line, relative to where the script was called from.
abs_path() { case "$1" in /*) echo "$1" ;; *) echo "$CALLER_DIR/$1" ;; esac; }

# Environment name → canonical lower-case name (development | qa | uat | production).
db_env_name() {
  case "$(echo "${1:-development}" | tr '[:upper:]' '[:lower:]')" in
    dev|development) echo development ;;
    qa) echo qa ;;
    uat) echo uat ;;
    prod|production) echo production ;;
    *) die "Unknown environment '$1'. Use development, qa, uat or production." ;;
  esac
}

_from_env_file() {
  grep -E '^[[:space:]]*(export[[:space:]]+)?ConnectionStrings(__|:)DefaultConnection[[:space:]]*=' "$1" | tail -n1 \
    | sed -E 's/^[^=]*=[[:space:]]*//; s/[[:space:]]+$//; s/^"(.*)"$/\1/; s/^'"'"'(.*)'"'"'$/\1/'
}
_from_json() { grep -o '"DefaultConnection"[[:space:]]*:[[:space:]]*"[^"]*"' "$1" | head -n1 | sed -E 's/^"DefaultConnection"[[:space:]]*:[[:space:]]*"(.*)"$/\1/'; }

# db_resolve_connection <env> <config-file-or-empty> <connection-or-empty>
# Sets DB_SOURCE, DB_TARGET (user@host:port/db, no password) and exports the connection variables.
db_resolve_connection() {
  local env="$1" config="$2" connection="$3"
  if [ -n "$connection" ]; then
    DB_SOURCE="--connection"
  else
    if [ -z "$config" ]; then config="$SOLUTION_DIR/.env.${env}"; fi
    [ -f "$config" ] || die "$config not found. Copy .env.example to .env.${env} (solution folder) and set ConnectionStrings__DefaultConnection."
    DB_SOURCE="$config"
    case "$config" in *.json) connection="$(_from_json "$config")" ;; *) connection="$(_from_env_file "$config")" ;; esac
  fi
  [ -n "$connection" ] || die "No ConnectionStrings__DefaultConnection in $DB_SOURCE."
  export ConnectionStrings__DefaultConnection="$connection"

  # Npgsql "Key=Value;…" → libpq variables.
  unset PGHOST PGPORT PGUSER PGPASSWORD PGDATABASE PGSSLMODE
  local part key value
  IFS=';' read -r -a _PARTS <<< "$connection"
  for part in "${_PARTS[@]}"; do
    [ -z "${part// /}" ] && continue
    key="$(echo "${part%%=*}" | tr -d ' ' | tr '[:upper:]' '[:lower:]')"
    value="${part#*=}"
    case "$key" in
      host|server) export PGHOST="$value" ;;
      port) export PGPORT="$value" ;;
      username|userid|user|uid) export PGUSER="$value" ;;
      password|pwd) export PGPASSWORD="$value" ;;
      database|db) export PGDATABASE="$value" ;;
      sslmode) export PGSSLMODE="$(echo "$value" | tr '[:upper:]' '[:lower:]')" ;;
    esac
  done
  [ -n "${PGHOST:-}" ] && [ -n "${PGDATABASE:-}" ] || die "The connection string in $DB_SOURCE has no Host or Database."
  export PGCONNECT_TIMEOUT="${PGCONNECT_TIMEOUT:-15}" PGAPPNAME="enricher-db-scripts"
  DB_TARGET="${PGUSER:-?}@${PGHOST}:${PGPORT:-5432}/${PGDATABASE}"
}

# Production asks for the database name, other environments for "yes"; skipped with --yes.
db_confirm() {
  local env="$1" assume_yes="$2" what="$3"
  $assume_yes && return 0
  if [ "$env" = "production" ]; then
    echo ""; echo "⚠️  PRODUCTION — ${what}"
    read -r -p "Type the database name (${PGDATABASE}) to continue: " _CONFIRM
    [ "$_CONFIRM" = "$PGDATABASE" ] || die "Cancelled."
  else
    read -r -p "${what} Continue? (yes/no): " _CONFIRM
    [ "$_CONFIRM" = "yes" ] || die "Cancelled."
  fi
}
