#!/bin/bash
# Windows kurulum dosyasını üretir: kurulum/cikti/Themis-Kurulum.exe
# Gerekenler: .NET SDK 8 veya üstü ve NSIS (macOS: brew install makensis)
set -euo pipefail
cd "$(dirname "$0")/.."

CIKTI="$PWD/kurulum/cikti"
GECICI="$(mktemp -d)"
trap 'rm -rf "$GECICI"' EXIT
mkdir -p "$CIKTI"

# --self-contained: hedef bilgisayarda .NET kurulu olması gerekmez.
dotnet publish src/Themis.Web -c Release -r win-x64 --self-contained true \
  -p:DebugType=none --artifacts-path "$GECICI/ara" -o "$GECICI/uygulama"
rm -f "$GECICI/uygulama/appsettings.Development.json"

# NSIS'in Türkçe karakterleri okuyabilmesi için UTF-8 gerekir.
LC_ALL=en_US.UTF-8 makensis -V2 -INPUTCHARSET UTF8 "-DKAYNAK=$GECICI/uygulama" "-DCIKTI=$CIKTI/Themis-Kurulum.exe" kurulum/themis.nsi
ls -lh "$CIKTI/Themis-Kurulum.exe"
