#!/usr/bin/env python3
"""Keeps each own runtime assembly's analyzer config in step with Assets/Default.globalconfig.

Unity gives an assembly whose folder holds `<Assembly>.globalconfig` that file instead of the project's
Default.globalconfig, not on top of it. So each such file (an area's, and the dev assemblies' under App and UI)
starts with a copy of Default and adds the rules for own code (statics cleanup, serialization and
API-compatibility errors) below the marker line.

    scripts/analyzer-config.py           rewrite every assembly file's copy from Default.globalconfig
    scripts/analyzer-config.py --check   exit 1 when an assembly file's copy differs (CI)

After editing Default.globalconfig, run it without --check and commit both."""
import sys
from pathlib import Path

DEFAULT = Path("Assets/Default.globalconfig")
CODE = Path("Assets/_Project/Code")
MARKER = "# ==== Above: a copy of Assets/Default.globalconfig (scripts/analyzer-config.py). Below: this assembly only. ===="


def area_files(root):
    return sorted((root / CODE).rglob("*.globalconfig"))


def rebuilt(default, text):
    if MARKER not in text:
        return None
    own = text.split(MARKER, 1)[1]
    return default.rstrip("\n") + "\n\n" + MARKER + own


def main():
    root = Path(__file__).resolve().parent.parent
    check = "--check" in sys.argv[1:]
    default = (root / DEFAULT).read_text()
    stale = []
    for path in area_files(root):
        text = path.read_text()
        wanted = rebuilt(default, text)
        name = path.relative_to(root).as_posix()
        if wanted is None:
            stale.append(f"{name}: no marker line; the file must end with it and the assembly's own lines")
            continue
        if wanted == text:
            continue
        if check:
            stale.append(f"{name}: its copy of Default.globalconfig is out of date")
        else:
            path.write_text(wanted)
            print(f"updated {name}")
    for line in stale:
        print(line)
    if stale:
        if check:
            print("Run scripts/analyzer-config.py and commit the assembly files.")
        return 1
    if check:
        print("Analyzer config: ok")
    return 0


if __name__ == "__main__":
    sys.exit(main())
