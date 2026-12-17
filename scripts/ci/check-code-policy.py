#!/usr/bin/env python3
"""The project's code policy: APIs and patterns banned in its C# code, or allowed only in their owner's
files. The rules are in code-policy.json beside this script, one per convention; a single exception goes in
code-policy.allow with its reason. Comments are ignored; string literals are kept (some rules look for
them). Needs no Unity.

Rule fields: Id; Pattern (a Python regex, matched per line); Scope `runtime` (Editor/ and Tests/ folders
excepted), `tests` (Tests/ folders only) or `all`; Owners, path regexes relative to Assets/_Project/Code where
the pattern is allowed; Inside, the name of a method the pattern is banned inside (it is allowed elsewhere);
Raw, true to match the text with its comments, over the whole file instead of per line; Reason, shown with
every hit.

code-policy.allow: `<rule id> <path relative to the repository root>  # why`, one per line."""
import json
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
CODE = "Assets/_Project/Code/"


def strip_comments(text):
    """The text with comments blanked (line breaks kept, so line numbers stay); strings and chars kept."""
    out = []
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        two = text[i:i + 2]
        if two == "//":
            while i < n and text[i] != "\n":
                i += 1
        elif two == "/*":
            end = text.find("*/", i + 2)
            end = n if end < 0 else end + 2
            out.append(re.sub(r"[^\n]", " ", text[i:end]))
            i = end
        elif c == '"' or two in ('@"', '$"') or text[i:i + 3] in ('$@"', '@$"'):
            start = i
            verbatim = "@" in text[i:i + 3].split('"')[0]
            i = text.index('"', i) + 1
            while i < n:
                if verbatim and text[i:i + 2] == '""':
                    i += 2
                elif not verbatim and text[i] == "\\":
                    i += 2
                elif text[i] == '"' or (not verbatim and text[i] == "\n"):
                    i += 1
                    break
                else:
                    i += 1
            out.append(text[start:i])
        elif c == "'":
            match = re.match(r"'(\\.|[^\\'\n])*'", text[i:])
            length = len(match.group(0)) if match else 1
            out.append(text[i:i + length])
            i += length
        else:
            out.append(c)
            i += 1
    return "".join(out)


def method_bodies(text, name):
    """(start, end) offsets of the bodies of every method called `name`."""
    for match in re.finditer(r"\b" + re.escape(name) + r"\s*\([^)]*\)\s*\{", text):
        depth, i = 1, match.end()
        while i < len(text) and depth:
            depth += {"{": 1, "}": -1}.get(text[i], 0)
            i += 1
        yield match.end(), i


def line_of(text, offset):
    return text.count("\n", 0, offset) + 1


def in_scope(rule, relative):
    scope = rule.get("Scope", "runtime")
    if scope == "all":
        return True
    segments = relative.split("/")[:-1]
    if scope == "tests":
        return "Tests" in segments
    return "Editor" not in segments and "Tests" not in segments


def main():
    root = Path(subprocess.run(["git", "rev-parse", "--show-toplevel"], capture_output=True, text=True,
                               check=True).stdout.strip())
    rules = json.loads((HERE / "code-policy.json").read_text())["Rules"]
    for rule in rules:
        rule["regex"] = re.compile(rule["Pattern"], re.MULTILINE)
        rule["owners"] = [re.compile(owner) for owner in rule.get("Owners", [])]
    allowed = set()
    allow_file = HERE / "code-policy.allow"
    if allow_file.exists():
        for line in allow_file.read_text().splitlines():
            entry = line.split("#", 1)[0].split()
            if len(entry) == 2:
                allowed.add((entry[0], entry[1]))
    known = {rule["Id"] for rule in rules}
    hits = [f"code-policy.allow: unknown rule {rule_id}" for rule_id, _ in sorted(allowed) if rule_id not in known]
    files = subprocess.run(["git", "-c", "core.quotepath=false", "ls-files", "-z", "--", f"{CODE}*.cs"],
                           cwd=root, capture_output=True, text=True, check=True).stdout.split("\0")
    for name in filter(None, files):
        relative = name[len(CODE):]
        raw = (root / name).read_text(encoding="utf-8-sig")
        code = strip_comments(raw)
        for rule in rules:
            if not in_scope(rule, relative) or (rule["Id"], name) in allowed:
                continue
            if any(owner.search(relative) for owner in rule["owners"]):
                continue
            text = raw if rule.get("Raw") else code
            if "Inside" in rule:
                spans = list(method_bodies(text, rule["Inside"]))
                found = [m for m in rule["regex"].finditer(text) if any(a <= m.start() < b for a, b in spans)]
            else:
                found = rule["regex"].finditer(text)
            for match in found:
                line = line_of(text, match.start())
                snippet = raw.splitlines()[line - 1].strip()
                hits.append(f"{name}:{line}: [{rule['Id']}] {snippet}\n    {rule['Reason']}")
    for hit in hits:
        print(hit)
    if hits:
        print(f"{len(hits)} code-policy hit(s). Fix the code, or add `<rule id> <path>  # why` to "
              "scripts/ci/code-policy.allow for a deliberate exception.")
        return 1
    print("Code policy: ok")
    return 0


if __name__ == "__main__":
    sys.exit(main())
