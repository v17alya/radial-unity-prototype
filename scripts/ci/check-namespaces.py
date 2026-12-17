#!/usr/bin/env python3
"""Every C# file under Assets/_Project/Code declares the namespace of its place: the area assembly's root
namespace, then the feature folder (the first folder inside the area), optionally followed by `.Tests` or
`.Editor` for a feature's tests and Editor code. Deeper folders add no level. `Game/Combat/Ui/HealthBar.cs`
is `<Root>.Game.Combat`; `Game/Tests/EditMode/X.cs` is `<Root>.Game.Tests`. Needs no Unity."""
import json
import re
import subprocess
import sys
from pathlib import Path

CODE = Path("Assets/_Project/Code")
EXEMPT = {"AssemblyInfo.cs"}
SUFFIXES = ("", ".Tests", ".Editor")
DECLARATION = re.compile(r"^\s*namespace\s+([A-Za-z_][\w.]*)\s*[;{]?", re.MULTILINE)


def area_namespace(area_folder):
    """The rootNamespace of the area's own .asmdef (the one directly in the area folder)."""
    for asmdef in sorted(area_folder.glob("*.asmdef")):
        data = json.loads(asmdef.read_text(encoding="utf-8-sig"))
        return data.get("rootNamespace") or data["name"]
    return None


def main():
    root = Path(subprocess.run(["git", "rev-parse", "--show-toplevel"], capture_output=True, text=True,
                               check=True).stdout.strip())
    files = subprocess.run(["git", "-c", "core.quotepath=false", "ls-files", "-z", "--", f"{CODE}/*.cs"],
                           cwd=root, capture_output=True, text=True, check=True).stdout.split("\0")
    roots = {}
    failures = []
    for name in filter(None, files):
        path = Path(name)
        if path.name in EXEMPT:
            continue
        parts = path.relative_to(CODE).parts
        area = parts[0]
        if area not in roots:
            roots[area] = area_namespace(root / CODE / area)
        base = roots[area]
        if base is None:
            failures.append(f"{name}: the area {area} has no .asmdef in its folder")
            continue
        feature = parts[1] if len(parts) > 2 else None
        prefix = base if feature is None or feature == "Tests" else f"{base}.{feature}"
        if feature == "Tests":
            allowed = [f"{base}.Tests"]
        else:
            allowed = [prefix + suffix for suffix in SUFFIXES]
        declared = DECLARATION.findall((root / path).read_text(encoding="utf-8-sig"))
        if not declared:
            failures.append(f"{name}: no namespace; expected {allowed[0]}")
        for namespace in declared:
            if namespace not in allowed:
                failures.append(f"{name}: namespace {namespace}; expected {' or '.join(allowed)}")
    for line in failures:
        print(line)
    if failures:
        print("A namespace follows the folder: <area root namespace>.<feature>; move the file or fix the line.")
        return 1
    print("Namespaces: ok")
    return 0


if __name__ == "__main__":
    sys.exit(main())
