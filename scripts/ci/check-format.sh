#!/usr/bin/env bash
# C# layout matches .editorconfig. Needs the .NET SDK and no Unity: --folder formats without a project.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

if ! dotnet format whitespace --folder Assets/_Project --verify-no-changes; then
    echo "Run scripts/format.sh and commit the result."
    exit 1
fi
echo "format: ok"
