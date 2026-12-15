#!/bin/bash
exec "$(dirname "$0")/core/db-apply.sh" tms 1_0_2 --env development "$@"
