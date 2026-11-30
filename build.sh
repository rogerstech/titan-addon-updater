#!/usr/bin/env bash
# Builds dist/TitanAddonUpdater.exe (.NET Framework 4.8, portable, no installer).
# Needs dotnet-sdk 8+ (runs on TitanApp: dotnet-sdk-10.0).
set -euo pipefail
cd "$(dirname "$0")"
rm -rf build dist src/TitanAddonUpdater/obj
mkdir -p dist
dotnet build src/TitanAddonUpdater/TitanAddonUpdater.csproj -c Release -o build --nologo -v quiet --no-incremental
cp build/TitanAddonUpdater.exe dist/
( cd dist && sha256sum TitanAddonUpdater.exe > SHA256SUMS.txt )
ls -la dist/ && cat dist/SHA256SUMS.txt
