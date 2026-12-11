#!/bin/bash
exec "$(dirname "$0")/core/docker-build.sh" "$@"
