#!/bin/bash
# Builds Docker images for every service (edu, rms, hms, tms, enricher) API + Worker.
#
#   ./docker-build.sh [--registry <registry>] [--tag <tag>] [--push]
#
# Examples:
#   ./docker-build.sh                                    # build locally, tag as latest
#   ./docker-build.sh --registry ghcr.io/myorg --tag v1.2.3 --push
set -euo pipefail

cd "$(dirname "$0")/.."

REGISTRY=""
TAG="latest"
PUSH=false
while [ $# -gt 0 ]; do case "$1" in
  --registry) REGISTRY="$2"; shift 2 ;;
  --tag) TAG="$2"; shift 2 ;;
  --push) PUSH=true; shift ;;
  *) echo "Unknown option $1" >&2; exit 1 ;;
esac; done

command -v docker >/dev/null 2>&1 || { echo "Docker CLI not found." >&2; exit 1; }

SERVICES=(
  "edu:edu.Api"
  "edu:edu.Worker"
  "rms:rms.Api"
  "rms:rms.Worker"
  "hms:hms.Api"
  "hms:hms.Worker"
  "tms:tms.Api"
  "tms:tms.Worker"
  "enricher:Enricher.Api"
  "enricher:Enricher.Worker"
)

for entry in "${SERVICES[@]}"; do
  SERVICE="${entry%%:*}"
  APP="${entry##*:}"
  DOCKERFILE="src/apps/${SERVICE}/${APP}/Dockerfile"
  IMAGE_NAME="${SERVICE}_${APP}"
  IMAGE_NAME_LOWER="$(echo "$IMAGE_NAME" | tr '[:upper:]' '[:lower:]')"
  if [ -n "$REGISTRY" ]; then
    FULL_TAG="${REGISTRY}/${IMAGE_NAME_LOWER}:${TAG}"
  else
    FULL_TAG="${IMAGE_NAME_LOWER}:${TAG}"
  fi
  [ -f "$DOCKERFILE" ] || { echo "Dockerfile not found: $DOCKERFILE" >&2; exit 1; }
  echo "=== Building ${IMAGE_NAME} -> ${FULL_TAG} ==="
  docker build -f "$DOCKERFILE" -t "$FULL_TAG" .
  if $PUSH; then
    echo "Pushing ${FULL_TAG}..."
    docker push "$FULL_TAG"
  fi
done

echo "Done: built ${#SERVICES[@]} image(s), tag=${TAG}"$([ -n "$REGISTRY" ] && echo " registry=${REGISTRY}")
