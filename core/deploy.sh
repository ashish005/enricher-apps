#!/bin/bash
# Deploys every service (edu, rms, hms, tms, enricher) API + Worker using Docker Compose.
#
#   ./deploy.sh [--env <env>] [--up|--down] [--build]
#
#   --env   Environment name (development, qa, uat, production). Default: production.
#   --up    Bring services up (default action).
#   --down  Tear services down.
#   --build Build images before starting.
set -euo pipefail

cd "$(dirname "$0")/.."

ENV_NAME="production"
ACTION="up"
BUILD=false
while [ $# -gt 0 ]; do case "$1" in
  --env) ENV_NAME="$2"; shift 2 ;;
  --up) ACTION="up"; shift ;;
  --down) ACTION="down"; shift ;;
  --build) BUILD=true; shift ;;
  *) echo "Unknown option $1" >&2; exit 1 ;;
esac; done

ENV_FILE=".env.${ENV_NAME}"
[ -f "$ENV_FILE" ] || { echo "Missing $ENV_FILE. Copy .env.example to $ENV_FILE and fill in values." >&2; exit 1; }

command -v docker >/dev/null 2>&1 || { echo "Docker CLI not found." >&2; exit 1; }
command -v docker compose >/dev/null 2>&1 || { echo "docker compose not found." >&2; exit 1; }

if [ "$ACTION" = "down" ]; then
  echo "=== Tearing down all services (env=${ENV_NAME}) ==="
  docker compose --env-file "$ENV_FILE" down
  echo "Done: services stopped."
  exit 0
fi

COMPOSE_ARGS=()
if $BUILD; then
  COMPOSE_ARGS+=(--build)
fi

echo "=== Bringing up all services (env=${ENV_NAME}) ==="
docker compose --env-file "$ENV_FILE" up -d "${COMPOSE_ARGS[@]}"
echo "Done: all services running."
