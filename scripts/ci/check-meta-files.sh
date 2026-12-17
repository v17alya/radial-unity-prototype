#!/usr/bin/env bash
# Every tracked file and folder under Assets/ and Packages/ has a tracked .meta, and every .meta has
# its file or folder. Reads git's index only, so it needs no Unity.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

fail=0
tracked=$(mktemp)
wanted=$(mktemp)
trap 'rm -f "$tracked" "$wanted"' EXIT

git -c core.quotepath=false ls-files -- Assets Packages | sort -u > "$tracked"

# What needs a .meta: each file that is not one, and each folder on the way to it.
# Unity skips names that start with a dot or end with a tilde, and everything inside them; an Android
# library folder (*.androidlib) has its own .meta and nothing inside it is imported.
grep -v '\.meta$' "$tracked" | awk -F/ '
    {
        # Top-level entries of Packages (manifest.json, an embedded package folder) carry no .meta.
        first = ($1 == "Packages") ? 3 : 2
        path = $1
        if (first == 3) path = path "/" $2
        for (i = first; i <= NF; i++) {
            name = $i
            if (name ~ /^\./ || name ~ /~$/) next
            path = path "/" name
            print path
            if (name ~ /\.androidlib$/) next
        }
    }' | sort -u > "$wanted"

while IFS= read -r asset; do
    if ! grep -qxF "$asset.meta" "$tracked"; then
        echo "missing .meta: $asset"
        fail=1
    fi
done < "$wanted"

while IFS= read -r meta; do
    asset=${meta%.meta}
    if ! grep -qxF "$asset" "$wanted"; then
        echo "dangling .meta: $meta"
        fail=1
    fi
done < <(grep '\.meta$' "$tracked")

if [ "$fail" -ne 0 ]; then
    echo "Commit each asset together with its .meta, and delete a .meta whose asset is gone."
    exit 1
fi
echo "meta files: ok"
