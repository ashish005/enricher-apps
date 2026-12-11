#!/bin/bash
# Applies a service's migration SQL scripts to an environment's database.
#
#   ./db-apply.sh <service> [--env <env>] [--dry-run] [--yes]
set -euo pipefail

[ $# -ge 1 ] || { echo "Usage: $0 <service> [--env <env>] [--dry-run] [--yes]" >&2; exit 1; }
SERVICE="$1"; shift
ENV_NAME="development"; 
DRY_RUN=false; 
ASSUME_YES=false
while [ $# -gt 0 ]; do case "$1" in --env) ENV_NAME="$2"; shift 2 ;; --dry-run) DRY_RUN=true; shift ;; --yes|-y) ASSUME_YES=true; shift ;; *) echo "Unknown option $1" >&2; exit 1 ;; esac; done

SVC_DIR="src/apps/$SERVICE"
[ -d "$SVC_DIR" ] || { echo "Service '$SERVICE' not found." >&2; exit 1; }
SQL_DIR=""
if [ -d "$SVC_DIR/Enricher.Migrations/sql" ]; then SQL_DIR="$SVC_DIR/Enricher.Migrations/sql"; elif [ -d "$SVC_DIR/${SERVICE}.Migrations/sql" ]; then SQL_DIR="$SVC_DIR/${SERVICE}.Migrations/sql"; else echo "No sql scripts folder for $SERVICE." >&2; exit 1; fi
[ -d "$SQL_DIR" ] || { echo "Scripts folder not found: $SQL_DIR" >&2; exit 1; }

command -v psql >/dev/null 2>&1 || { echo "psql not found." >&2; exit 1; }

# Resolve connection
SOLUTION_DIR="$(pwd)"
CONN="$(grep -E '^[[:space:]]*(export[[:space:]]+)?ConnectionStrings(__|:)DefaultConnection[[:space:]]*=' "$SOLUTION_DIR/.env.${ENV_NAME}" 2>/dev/null | tail -n1 | sed -E 's/^[^=]*=[[:space:]]*//; s/[[:space:]]+$//; s/^"(.*)"$/\1/; s/^'"'"'(.*)'"'"'$/\1/')"
[ -n "$CONN" ] || { echo "No ConnectionStrings__DefaultConnection in .env.${ENV_NAME}." >&2; exit 1; }
export ConnectionStrings__DefaultConnection="$CONN"
unset PGHOST PGPORT PGUSER PGPASSWORD PGDATABASE PGSSLMODE
IFS=';' read -r -a _PARTS <<< "$CONN"
for part in "${_PARTS[@]}"; do
  [ -z "${part// /}" ] && continue
  key="$(echo "${part%%=*}" | tr -d ' ' | tr '[:upper:]' '[:lower:]')"; value="${part#*=}"
  case "$key" in host|server) export PGHOST="$value" ;; port) export PGPORT="$value" ;; username|userid|user|uid) export PGUSER="$value" ;; password|pwd) export PGPASSWORD="$value" ;; database|db) export PGDATABASE="$value" ;; sslmode) export PGSSLMODE="$(echo "$value" | tr '[:upper:]' '[:lower:]')" ;; esac
done
[ -n "${PGHOST:-}" ] && [ -n "${PGDATABASE:-}" ] || { echo "Connection string has no Host or Database." >&2; exit 1; }
export PGCONNECT_TIMEOUT="${PGCONNECT_TIMEOUT:-15}"
PSQL=(psql -X -q -v ON_ERROR_STOP=1)
"${PSQL[@]}" -tAc "SELECT 1" >/dev/null 2>&1 || { echo "Cannot connect to ${PGUSER}@${PGHOST}:${PGPORT:-5432}/${PGDATABASE}." >&2; exit 1; }

HISTORY='edu."__MigrationsHistory"'  # placeholder; schema comes from each service's DbContext. Use public if unknown.
# Determine history schema per service (default public; enricher uses enricher).
case "$SERVICE" in enricher) HISTORY='enricher."__MigrationsHistory"' ;; *) HISTORY='public."__MigrationsHistory"' ;; esac

APPLIED=""
if [ "$("${PSQL[@]}" -tAc "SELECT to_regclass('${HISTORY}') IS NOT NULL")" = "t" ]; then
  APPLIED="$("${PSQL[@]}" -tAc "SELECT string_agg(\"MigrationId\", ' ' ORDER BY \"MigrationId\") FROM ${HISTORY}")"
fi
APPLIED=" ${APPLIED:-} "
is_applied() { case "$APPLIED" in *" $1 "*) return 0 ;; *) return 1 ;; esac; }

CANDIDATES="$(for f in "$SQL_DIR"/*.sql; do [ -f "$f" ] || continue; first="$(grep -oE "VALUES \('[^']+'" "$f" | sed -E "s/VALUES \('//; s/'$//" | tr '\n' ' ' | awk '{print $1}')"; [ -n "$first" ] && echo "$first $f"; done | sort | awk '{print $2}')"
[ -n "$CANDIDATES" ] || { echo "No migration scripts in $SQL_DIR." >&2; exit 1; }

PENDING=()
for f in $CANDIDATES; do
  ids="$(grep -oE "VALUES \('[^']+'" "$f" | sed -E "s/VALUES \('//; s/'$//")"
  [ -n "$ids" ] || continue
  total=0; done_count=0
  for id in $ids; do total=$((total+1)); is_applied "$id" && done_count=$((done_count+1)); done
  [ "$done_count" -eq "$total" ] && continue
  PENDING+=("$f")
done

echo "🎯 Target:  ${PGUSER}@${PGHOST}:${PGPORT:-5432}/${PGDATABASE}"
[ ${#PENDING[@]} -eq 0 ] && { echo "✅ Nothing to apply; up to date."; exit 0; }
echo "🧩 To apply, in order:"
for f in "${PENDING[@]}"; do echo "   - $(basename "$f")"; done
$DRY_RUN && { echo "🔎 Dry run: nothing changed."; exit 0; }

if ! $ASSUME_YES; then
  read -r -p "Apply ${#PENDING[@]} script(s)? (yes/no): " CONFIRM
  [ "$CONFIRM" = "yes" ] || { echo "Cancelled." >&2; exit 1; }
fi

for f in "${PENDING[@]}"; do
  echo "▶️  Applying $(basename "$f")…"
  if ! "${PSQL[@]}" -f "$f"; then echo "❌ $(basename "$f") failed." >&2; exit 1; fi
  echo "   done"
done
echo "✅ Applied ${#PENDING[@]} script(s)."
