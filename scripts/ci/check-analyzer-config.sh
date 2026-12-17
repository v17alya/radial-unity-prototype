#!/usr/bin/env bash
# Each own runtime assembly's .globalconfig starts with a copy of Assets/Default.globalconfig (Unity reads that
# file instead of Default, not on top of it): fails when a copy is out of date. Needs no Unity.
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"
python3 scripts/analyzer-config.py --check
