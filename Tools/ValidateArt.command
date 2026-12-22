#!/bin/zsh
set -eu
cd "$(dirname "$0")/.."
unity='/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity'
r="$(printenv GREYWOOD_ART_VALIDATION_REPORT || true)"
if [[ -z "$r" ]]; then r="$PWD/Builds/ArtValidation/StaticImport-$(date +%Y%m%d-%H%M%S).json"; fi
mkdir -p "$(dirname "$r")"
GREYWOOD_ART_VALIDATION_REPORT="$r" "$unity" -batchmode -quit -projectPath "$PWD" -buildTarget StandaloneOSX -executeMethod StaticArtValidation.Validate -logFile "$r.log"
echo "Actual Unity asset report: $r"
