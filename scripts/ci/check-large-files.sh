#!/usr/bin/env bash
# No tracked file over the limit outside Git LFS. GitHub warns at 50 MB and refuses 100 MB; a binary
# of a few MB already bloats every clone, so the limit is low and .gitattributes sends binaries to LFS.
# Sizes come from git's index, so a local run checks what would be committed, not the working tree
# (an Editor that filled a font asset nobody staged passes).
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

limit_kb=${LARGE_FILE_LIMIT_KB:-2048}
fail=0
entries=$(mktemp)
sizes=$(mktemp)
trap 'rm -f "$entries" "$sizes"' EXIT

# "<mode> <blob> <stage>\t<path>" per indexed file, then each blob's size in one git call.
git -c core.quotepath=false ls-files -s > "$entries"
cut -f1 "$entries" | cut -d' ' -f2 | git cat-file --batch-check='%(objectname) %(objectsize)' > "$sizes"

while IFS=$'\t' read -r size_kb file; do
    [ "$size_kb" -le "$limit_kb" ] && continue
    filter=$(git check-attr filter -- "$file" | sed 's/.*: filter: //')
    if [ "$filter" != "lfs" ]; then
        echo "over ${limit_kb} KB and not in LFS: $file (${size_kb} KB)"
        fail=1
    fi
done < <(awk -F'\t' 'NR == FNR { split($0, s, " "); size[s[1]] = s[2]; next }
                     { split($1, e, " "); printf "%d\t%s\n", size[e[2]] / 1024, $2 }' "$sizes" "$entries")

if [ "$fail" -ne 0 ]; then
    echo "Add the file type to .gitattributes as lfs, then: git rm --cached <file> && git add <file>."
    exit 1
fi
echo "large files: ok"
