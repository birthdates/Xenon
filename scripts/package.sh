#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
DIST_DIR="$ROOT_DIR/dist"

rm -rf "$DIST_DIR"
mkdir -p "$DIST_DIR/patcher" "$DIST_DIR/runtime"

cd "$ROOT_DIR"
dotnet build Xenon.slnx -c Release
dotnet test tests/Xenon.Tests/Xenon.Tests.csproj -c Release --no-build

cp src/Xenon.Runtime/bin/Release/net10.0/Xenon.Runtime.dll "$DIST_DIR/runtime/"
dotnet publish src/Xenon.Patcher/Xenon.Patcher.csproj -c Release -o "$DIST_DIR/patcher"
cp xenon.patches.json "$DIST_DIR/"
cp README.md "$DIST_DIR/"

echo "[Xenon] Packaged release into: $DIST_DIR"
