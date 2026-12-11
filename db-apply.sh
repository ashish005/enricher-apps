#!/bin/bash
exec "$(dirname "$0")/core/db-apply.sh" edu 1_0_1 --env production "$@"
