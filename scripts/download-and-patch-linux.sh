#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
WORK_DIR="${1:-$ROOT_DIR/.linux-rust}"
TARGET_OS="${2:-linux}"
DD_DIR="$WORK_DIR/depotdownloader"
RUST_DIR="$WORK_DIR/rust-$TARGET_OS"

mkdir -p "$DD_DIR" "$RUST_DIR"

if [ ! -x "$DD_DIR/DepotDownloader" ]; then
  echo "[Xenon] Downloading DepotDownloader for Linux x64..."
  curl -sSL -o "$DD_DIR/dd.zip" "https://github.com/SteamRE/DepotDownloader/releases/download/DepotDownloader_3.4.0/DepotDownloader-linux-x64.zip"
  unzip -o "$DD_DIR/dd.zip" -d "$DD_DIR"
  chmod +x "$DD_DIR/DepotDownloader"
fi

echo 'regex:RustDedicated_Data/Managed/.*\.dll$' > "$DD_DIR/filelist.txt"
echo "[Xenon] Downloading $TARGET_OS Rust Dedicated Server Managed DLLs (App 258550, -os $TARGET_OS)..."
"$DD_DIR/DepotDownloader" -app 258550 -os "$TARGET_OS" -filelist "$DD_DIR/filelist.txt" -dir "$RUST_DIR"

echo "[Xenon] Building Xenon.Runtime (netstandard2.1) and Xenon.Patcher (Release)..."
cd "$ROOT_DIR"
dotnet publish src/Xenon.Runtime/Xenon.Runtime.csproj -f netstandard2.1 -c Release -o "$WORK_DIR/runtime-pub"
dotnet build src/Xenon.Patcher/Xenon.Patcher.csproj -c Release

cp "$WORK_DIR/runtime-pub/"*.dll "$RUST_DIR/RustDedicated_Data/Managed/"
cp "$WORK_DIR/runtime-pub/Xenon.Runtime.dll" "$ROOT_DIR/Xenon.Runtime.dll"

PATCH_MANIFEST="$WORK_DIR/xenon.linux.patches.json"
cp "$ROOT_DIR/xenon.patches.json" "$PATCH_MANIFEST"

python3 -c "
import json
with open('$PATCH_MANIFEST') as f:
    m = json.load(f)
m['TargetAssembly'] = '$RUST_DIR/RustDedicated_Data/Managed/Assembly-CSharp.dll'
m['OutputAssembly'] = '$RUST_DIR/RustDedicated_Data/Managed/Assembly-CSharp.patched.dll'
m['RuntimeAssembly'] = '$ROOT_DIR/Xenon.Runtime.dll'
with open('$PATCH_MANIFEST', 'w') as f:
    json.dump(m, f, indent=2)
"

echo "[Xenon] Populating patterns and patching Linux Assembly-CSharp.dll..."
dotnet run --project src/Xenon.Patcher -c Release -- populate-patterns "$PATCH_MANIFEST"
dotnet run --project src/Xenon.Patcher -c Release -- patch "$PATCH_MANIFEST"

rm -f "$ROOT_DIR/Xenon.Runtime.dll"
echo "[Xenon] Done! Patched Linux DLL: $RUST_DIR/RustDedicated_Data/Managed/Assembly-CSharp.patched.dll"
