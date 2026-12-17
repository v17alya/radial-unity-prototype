#!/usr/bin/env bash
# No two tracked .meta files share a GUID: Unity then resolves references to one of them at random.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

duplicates=$(git -c core.quotepath=false ls-files -z -- '*.meta' \
    | xargs -0 grep -H -m1 '^guid: ' 2>/dev/null \
    | awk -F':guid: ' '{ files[$2] = files[$2] "\n  " $1; count[$2]++ }
        END { for (guid in count) if (count[guid] > 1) print "duplicate guid " guid ":" files[guid] }')

if [ -n "$duplicates" ]; then
    echo "$duplicates"
    echo "A copied asset keeps its GUID: delete the copy's .meta and let Unity write a new one."
    exit 1
fi
echo "guids: ok"
