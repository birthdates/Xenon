#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"
WORK_DIR="${1:-$ROOT_DIR/.linux-rust-boot}"
DD_DIR="$WORK_DIR/depotdownloader"
SERVER_DIR="$WORK_DIR/server"
LOG_FILE="$WORK_DIR/rust_boot.log"

mkdir -p "$DD_DIR" "$SERVER_DIR"

if [ ! -x "$DD_DIR/DepotDownloader" ]; then
  echo "[Xenon] Downloading DepotDownloader for Linux x64..."
  curl -sSL -o "$DD_DIR/dd.zip" "https://github.com/SteamRE/DepotDownloader/releases/download/DepotDownloader_3.4.0/DepotDownloader-linux-x64.zip"
  unzip -o "$DD_DIR/dd.zip" -d "$DD_DIR"
  chmod +x "$DD_DIR/DepotDownloader"
fi

echo "[Xenon] Downloading full Linux Rust Dedicated Server (App 258550, -os linux)..."
"$DD_DIR/DepotDownloader" -app 258550 -os linux -dir "$SERVER_DIR"

cd "$ROOT_DIR"
dotnet publish src/Xenon.Runtime/Xenon.Runtime.csproj -f netstandard2.1 -c Release -o "$WORK_DIR/runtime-pub"
dotnet build src/Xenon.Patcher/Xenon.Patcher.csproj -c Release

cp "$WORK_DIR/runtime-pub/"*.dll "$SERVER_DIR/RustDedicated_Data/Managed/"
cp "$WORK_DIR/runtime-pub/Xenon.Runtime.dll" "$ROOT_DIR/Xenon.Runtime.dll"

PATCH_MANIFEST="$WORK_DIR/xenon.boot.patches.json"
cp "$ROOT_DIR/xenon.patches.json" "$PATCH_MANIFEST"

python3 -c "
import json
with open('$PATCH_MANIFEST') as f:
    m = json.load(f)
m['TargetAssembly'] = '$SERVER_DIR/RustDedicated_Data/Managed/Assembly-CSharp.dll'
m['OutputAssembly'] = '$SERVER_DIR/RustDedicated_Data/Managed/Assembly-CSharp.patched.dll'
m['RuntimeAssembly'] = '$ROOT_DIR/Xenon.Runtime.dll'
with open('$PATCH_MANIFEST', 'w') as f:
    json.dump(m, f, indent=2)
"

dotnet run --project src/Xenon.Patcher -c Release -- populate-patterns "$PATCH_MANIFEST"
dotnet run --project src/Xenon.Patcher -c Release -- patch "$PATCH_MANIFEST"
rm -f "$ROOT_DIR/Xenon.Runtime.dll"

cp "$SERVER_DIR/RustDedicated_Data/Managed/Assembly-CSharp.patched.dll" \
   "$SERVER_DIR/RustDedicated_Data/Managed/Assembly-CSharp.dll"

# Install smoke-test plugin that verifies OnStartup + OnTick and exits 0 cleanly
mkdir -p "$SERVER_DIR/xenon/plugins"
cat > "$SERVER_DIR/xenon/plugins/CiSmokeTest.cs" << 'EOF'
using System;
using Xenon.Runtime.Plugins;

public class CiSmokeTest : Plugin
{
    private bool _started;

    public void OnStartup()
    {
        _started = true;
        Log("[XENON_CI_OK] OnStartup fired!");
    }

    public void OnTick()
    {
        if (!_started) return;
        Log("[XENON_CI_OK] OnTick fired! Exiting cleanly.");
        Environment.Exit(0);
    }
}
EOF

echo "[Xenon] Booting patched RustDedicated (300s timeout)..."
chmod +x "$SERVER_DIR/RustDedicated"
touch "$LOG_FILE"
tail -n 0 -F "$LOG_FILE" &
TAIL_PID=$!

cd "$SERVER_DIR"
export LD_LIBRARY_PATH="$SERVER_DIR:$SERVER_DIR/RustDedicated_Data/Plugins/x86_64:${LD_LIBRARY_PATH:-}"

"$SERVER_DIR/RustDedicated" \
  -batchmode -nographics \
  +server.worldsize 1000 \
  +server.seed 1 \
  +server.nav_disable 1 \
  +server.hostname "Xenon CI" \
  -logfile "$LOG_FILE" &
RUST_PID=$!

trap 'kill $TAIL_PID $RUST_PID 2>/dev/null || true' EXIT

DEADLINE=$((SECONDS + 300))
FOUND=0
while [ $SECONDS -lt $DEADLINE ]; do
  if grep -q "\[XENON_CI_OK\] OnTick fired!" "$LOG_FILE" 2>/dev/null; then
    FOUND=1
    break
  fi
  if ! kill -0 "$RUST_PID" 2>/dev/null; then
    break
  fi
  sleep 1
done

kill -TERM "$RUST_PID" 2>/dev/null || true
sleep 2
kill -KILL "$RUST_PID" 2>/dev/null || true
kill "$TAIL_PID" 2>/dev/null || true

if [ "$FOUND" -ne 1 ]; then
  echo "[Xenon] ERROR: Did not see [XENON_CI_OK] OnTick fired! within 300s"
  exit 1
fi

echo "[Xenon] Verified patched Linux RustDedicated booted and executed Xenon hooks!"
