#!/usr/bin/env bash
set -euo pipefail

GODOT_BIN="${GODOT_BIN:-/c/Applications/Godot/v4.7.2/Godot_v4.7.2-stable_mono_win64_console.exe}"

dotnet build --no-restore
"$GODOT_BIN" --headless --path . --quit-after 3
