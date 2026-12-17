#!/usr/bin/env bash
# Fixes what a tool can fix in the C# of Assets/_Project: layout always; code style (modifier order, using order,
# unused usings, accessibility modifiers) when the projects Unity generates are present. Naming and member order
# have no mass fix.
#   scripts/format.sh              the files this branch changed: committed since it left the default branch,
#                                  staged, unstaged and untracked
#   scripts/format.sh <file.cs>... those files
#   scripts/format.sh --all        every file
# Each .csproj lists its scripts by name, so regenerate them after adding files (Unity closed):
#   unity run <project> --no-tail -- -executeMethod Packages.Rider.Editor.RiderScriptEditor.SyncSolution
# The generated projects don't carry Assets/Default.globalconfig, so the run puts a copy at the root
# (git-ignored) for dotnet format to read the rules, and formats per .csproj: on the .sln it finds nothing.
set -euo pipefail
cd "$(dirname "$0")/.."

folder=Assets/_Project
all=false
files=()
if [ "${1:-}" = "--all" ]; then
    all=true
else
    if [ $# -gt 0 ]; then
        listed=$(printf '%s\n' "$@")
    else
        default=$(git rev-parse --abbrev-ref origin/HEAD 2>/dev/null || echo main)
        base=$(git merge-base HEAD "$default" 2>/dev/null || git rev-parse HEAD)
        listed=$(git diff --name-only "$base" -- "$folder"; git ls-files --others --exclude-standard -- "$folder")
    fi
    while IFS= read -r file; do
        case "$file" in
            "$folder"/*.cs) [ -f "$file" ] && files+=("$file") ;;
        esac
    done <<< "$(printf '%s\n' "$listed" | sed 's|^\./||' | sort -u)"
    if [ ${#files[@]} -eq 0 ]; then
        echo "No changed C# file under $folder: nothing to format (--all formats every file)."
        exit 0
    fi
fi

if $all; then
    dotnet format whitespace "$folder" --folder
else
    # With --folder the paths to include are relative to the folder.
    dotnet format whitespace "$folder" --folder --include "${files[@]#"$folder"/}"
fi

projects=$(find . -maxdepth 1 -name '*.csproj' | sort)
if [ -z "$projects" ]; then
    echo "No .csproj here: code style not fixed. Generate them (Unity closed):"
    echo "  unity run \"$PWD\" --no-tail -- -executeMethod Packages.Rider.Editor.RiderScriptEditor.SyncSolution"
    exit 0
fi

if [ -e .globalconfig ]; then
    echo "A root .globalconfig exists already: remove it, the run writes its own copy of Assets/Default.globalconfig." >&2
    exit 1
fi
cp Assets/Default.globalconfig .globalconfig
trap 'rm -f .globalconfig' EXIT

if $all; then
    for project in $projects; do
        dotnet format style "$project" --severity warn --no-restore --include "$folder/"
    done
    exit 0
fi

# Only the projects that list a file: loading each project is most of the run.
unlisted=("${files[@]}")
for project in $projects; do
    mine=()
    for file in "${files[@]}"; do
        if grep -qF "Include=\"$file\"" "$project"; then
            mine+=("$file")
        fi
    done
    if [ ${#mine[@]} -gt 0 ]; then
        dotnet format style "$project" --severity warn --no-restore --include "${mine[@]}"
        for file in "${mine[@]}"; do
            for i in "${!unlisted[@]}"; do
                if [ "${unlisted[$i]}" = "$file" ]; then
                    unset 'unlisted[i]'
                fi
            done
        done
    fi
done
for file in ${unlisted[@]+"${unlisted[@]}"}; do
    echo "In no .csproj, code style not fixed (regenerate them: RiderScriptEditor.SyncSolution, see the header): $file"
done
