#!/usr/bin/env bash
# No signing key or service credential is tracked. A secret once committed stays in the history: the only
# ways out are a history rewrite or a key rotation. Local copies live beside the repository, in
# ../Secrets/<product>/, where the build tool looks for the upload key.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

fail=0
keys=0

while IFS= read -r file; do
    echo "tracked secret: $file"
    keys=1
done < <(git -c core.quotepath=false ls-files | grep -iE '\.(keystore|jks|p8|p12|pem|mobileprovision)$|service-account' || true)

# A Google service-account key under any name.
while IFS= read -r file; do
    echo "tracked service-account key: $file"
    keys=1
done < <(git -c core.quotepath=false grep -lE '"type"[[:space:]]*:[[:space:]]*"service_account"' -- '*.json' || true)

# The upload key's path and alias are set in memory for one build and cleared after it: saved, they name one machine's key.
settings=ProjectSettings/ProjectSettings.asset
if git ls-files --error-unmatch "$settings" >/dev/null 2>&1; then
    while IFS= read -r line; do
        echo "signing input saved in $settings:$line (clear it: the build tool sets it for one build)"
        fail=1
    done < <(git show ":$settings" | grep -E '^  (AndroidKeystoreName|AndroidKeyaliasName): *[^ ]' || true)
fi

if [ "$keys" -ne 0 ]; then
    echo "Remove it from the index (git rm --cached <file>), move it to ../Secrets/<product>/ beside the repository, and rotate the key: it is in the history."
    exit 1
fi
[ "$fail" -eq 0 ] || exit 1
echo "secrets: ok"
