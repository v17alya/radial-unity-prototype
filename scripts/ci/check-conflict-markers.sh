#!/usr/bin/env bash
# No merge conflict markers left in tracked text files. A scene or prefab with markers still opens
# in git's eyes, and Unity then drops the objects it can't parse.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

if git -c core.quotepath=false grep -n -I -E '^(<<<<<<<|>>>>>>>) ' -- . ':!scripts/ci'; then
    echo "Resolve the conflicts above; for scenes and prefabs use UnityYAMLMerge (git mergetool)."
    exit 1
fi
echo "conflict markers: ok"
